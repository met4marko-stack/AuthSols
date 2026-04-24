using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AuthModule.Dtos.Pagination;

public class PaginationParamsDto : IValidatableObject
{
    public bool IsPaged { get; set; } = true;
    public int Page { get; set; } = 1;
    
    private int _pageSize = 10;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value;
    }

    public string FieldName { get; set; }
    public string FieldValue { get; set; }
    public string SortBy { get; set; }
    public string SortDirection { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IsPaged)
        {
            if (Page <= 0)
                yield return new ValidationResult("La página debe ser mayor que 0.", new[] { nameof(Page) });

            if (PageSize <= 0)
                yield return new ValidationResult("El tamaño de página debe ser mayor que 0.", new[] { nameof(PageSize) });
            
            if (PageSize > 100)
                yield return new ValidationResult("Por seguridad, no puedes pedir más de 100 registros por página.", new[] { nameof(PageSize) });
        }
    }
}