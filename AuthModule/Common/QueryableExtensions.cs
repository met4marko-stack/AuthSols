using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Collections;
using AuthModule.Dtos;
using AuthModule.Dtos.Pagination;

namespace AuthModule.Extensions;

public static class QueryableExtensions
{
    /// <summary>
    /// Aplica filtros, ordenación y paginación en un solo paso.
    /// Devuelve la consulta lista y el conteo total.
    /// </summary>
    public static (IQueryable<TEntity> Query, int TotalCount) ApplyFilters<TEntity>(
        this IQueryable<TEntity> query,
        PaginationParamsDto paginationParams)
        where TEntity : class
    {
        query = query.ApplyFieldFilter(paginationParams);
        var totalCount = query.Count(); 
        query = query.ApplySorting(paginationParams);
        query = query.ApplyPagination(paginationParams);

        return (query, totalCount);
    }

    public static IQueryable<TEntity> ApplyFieldFilter<TEntity>(
        this IQueryable<TEntity> query,
        PaginationParamsDto paginationParams)
        where TEntity : class
    {
        if (string.IsNullOrWhiteSpace(paginationParams.FieldValue))
            return query;

        var parameter = Expression.Parameter(typeof(TEntity), "w");
        var fieldValueLower = paginationParams.FieldValue.ToLower();
        var constant = Expression.Constant(fieldValueLower, typeof(string));
        var toLowerMethod = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes);
        var containsMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) });

        Expression finalExpression = null;

        if (!string.IsNullOrWhiteSpace(paginationParams.FieldName))
        {
            // Usamos el constructor recursivo para navegar por las tablas
            var properties = paginationParams.FieldName.Split('.');
            finalExpression = BuildCondition(parameter, properties, 0, toLowerMethod, containsMethod, constant);
        }
        else
        {
            // Búsqueda Global en tabla principal (Se mantiene igual)
            var stringProps = typeof(TEntity).GetProperties().Where(p => p.PropertyType == typeof(string));
            foreach (var prop in stringProps)
            {
                var propertyAccess = Expression.Property(parameter, prop);
                var propertyToLower = Expression.Call(propertyAccess, toLowerMethod!);
                var containsCall = Expression.Call(propertyToLower, containsMethod!, constant);

                finalExpression = finalExpression == null
                    ? containsCall
                    : Expression.OrElse(finalExpression, containsCall);
            }
        }

        if (finalExpression == null) return query;

        var lambda = Expression.Lambda<Func<TEntity, bool>>(finalExpression, parameter);
        return query.Where(lambda);
    }

    // EL MOTOR RECURSIVO: Este método hace la magia de caminar por los puntos y listas
    private static Expression BuildCondition(
        Expression parameter, 
        string[] properties, 
        int index, 
        MethodInfo toLowerMethod, 
        MethodInfo containsMethod, 
        ConstantExpression constant)
    {
        var currentType = parameter.Type;
        var propertyName = properties[index];
        var propertyNamePascal = char.ToUpper(propertyName[0]) + propertyName.Substring(1);

        var propertyInfo = currentType.GetProperty(propertyNamePascal, 
            BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

        if (propertyInfo == null)
            throw new ArgumentException($"La propiedad '{propertyName}' no existe en {currentType.Name}.");

        var propertyAccess = Expression.Property(parameter, propertyInfo);

        if (index == properties.Length - 1)
        {
            Expression propertyAsString = propertyInfo.PropertyType != typeof(string)
                ? Expression.Call(propertyAccess, typeof(object).GetMethod(nameof(object.ToString), Type.EmptyTypes)!)
                : propertyAccess;

            var propertyToLower = Expression.Call(propertyAsString, toLowerMethod!);
            return Expression.Call(propertyToLower, containsMethod!, constant);
        }

        // CASO B: Es una Lista/Colección (ej. "UserRoles"). Inyectamos un ".Any()"
        if (typeof(IEnumerable).IsAssignableFrom(propertyInfo.PropertyType) && propertyInfo.PropertyType != typeof(string))
        {
            // Extraemos el tipo interno de la lista (es decir, saca 'UserRol' de 'ICollection<UserRol>')
            var elementType = propertyInfo.PropertyType.IsGenericType 
                ? propertyInfo.PropertyType.GetGenericArguments()[0] 
                : propertyInfo.PropertyType.GetElementType();

            var innerParameter = Expression.Parameter(elementType!, "inner");
            
            // Nos llamamos a nosotros mismos para procesar lo que sigue (ej. "Rol.Name")
            var innerCondition = BuildCondition(innerParameter, properties, index + 1, toLowerMethod, containsMethod, constant);
            var anyLambda = Expression.Lambda(innerCondition, innerParameter);

            // Armamos dinámicamente la llamada a Enumerable.Any(...)
            var anyMethod = typeof(Enumerable).GetMethods()
                .First(m => m.Name == "Any" && m.GetParameters().Length == 2)
                .MakeGenericMethod(elementType!);

            return Expression.Call(anyMethod, propertyAccess, anyLambda);
        }

        // CASO C: Es un Objeto Simple (ej. "Rol"). Simplemente seguimos bajando de nivel.
        return BuildCondition(propertyAccess, properties, index + 1, toLowerMethod, containsMethod, constant);
    }

    public static IQueryable<TEntity> ApplySorting<TEntity>(
        this IQueryable<TEntity> query,
        PaginationParamsDto paginationParams)
        where TEntity : class
    {
        if (string.IsNullOrWhiteSpace(paginationParams.SortBy))
        {
            var defaultProperty = typeof(TEntity).GetProperty("Id");
            if (defaultProperty != null)
            {
                var defaultParameter = Expression.Parameter(typeof(TEntity), "x");
                var defaultPropertyAccess = Expression.Property(defaultParameter, defaultProperty);
                var defaultOrderByExp = Expression.Lambda<Func<TEntity, object>>(
                    Expression.Convert(defaultPropertyAccess, typeof(object)), defaultParameter);
                return query.OrderBy(defaultOrderByExp);
            }
            return query;
        }

        var propertyName = char.ToUpper(paginationParams.SortBy[0]) + paginationParams.SortBy.Substring(1);
        var parameter = Expression.Parameter(typeof(TEntity), "x");
        var propertyAccess = Expression.Property(parameter, propertyName);
        var orderByExp = Expression.Lambda<Func<TEntity, object>>(
            Expression.Convert(propertyAccess, typeof(object)), parameter);

        if (!string.IsNullOrWhiteSpace(paginationParams.SortDirection) &&
            paginationParams.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase))
        {
            return query.OrderByDescending(orderByExp);
        }

        return query.OrderBy(orderByExp);
    }

    public static IQueryable<TEntity> ApplyPagination<TEntity>(
        this IQueryable<TEntity> query,
        PaginationParamsDto paginationParams)
        where TEntity : class
    {
        if (paginationParams.IsPaged)
        {
            query = query
                .Skip((paginationParams.Page - 1) * paginationParams.PageSize)
                .Take(paginationParams.PageSize);
        }

        return query;
    }
}