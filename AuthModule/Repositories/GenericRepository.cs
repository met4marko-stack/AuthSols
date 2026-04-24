using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AuthModule.Data;
using AuthModule.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;


namespace AuthModule.Repositories
{
    public class GenericRepository<T>(AuthDbContext context) : IGenericRepository<T> where T : class
    {
        protected readonly AuthDbContext _context = context;
        private IDbContextTransaction _transaction;
        private readonly DbSet<T> _dbSet = context.Set<T>();

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                _transaction.Commit();
                _transaction.Dispose();
                await Task.CompletedTask;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                _transaction.Rollback();
                _transaction.Dispose();
                await Task.CompletedTask;
            }
        }

        public virtual IQueryable<T> GetWithInclude(Expression<Func<T, bool>> predicate = null, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet.AsQueryable();

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return query;
        }

        public virtual async Task<T> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
        public virtual T GetFirst(Expression<Func<T, bool>> predicate) => _dbSet.FirstOrDefault(predicate);
        public virtual async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.AsNoTracking().ToListAsync();
        public virtual async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) =>
            await _dbSet.AnyAsync(predicate);
        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
            await _dbSet.Where(predicate).ToListAsync();

        public virtual async Task<int> CountAsync(Expression<Func<T, bool>> predicate) =>
            await _dbSet.Where(predicate).CountAsync();
        public virtual async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
        public virtual void Update(T entity) => _dbSet.Update(entity);
        public virtual void Delete(T entity) => _dbSet.Remove(entity);
        public virtual async Task SaveData() => await _context.SaveChangesAsync();
        public virtual IQueryable<T> GetFilteredAsync() => _dbSet;
        public virtual IQueryable<T> AsQueryable() => _dbSet.AsQueryable();

        public virtual async Task<List<T>> GetListAsync(Expression<Func<T, bool>> predicate = null, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet.AsQueryable();

            if (predicate != null)
                query = query.Where(predicate);

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return await query.AsNoTracking().ToListAsync();
        }

        public virtual async Task<List<T>> FromSqlRawAsync(string sql, params object[] parameters)
        {
            return await _dbSet
                .FromSqlRaw(sql, parameters)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}