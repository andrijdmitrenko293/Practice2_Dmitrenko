using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MusicStore.Models;

public class YearRangeAttribute : ValidationAttribute
{
    private readonly int _minYear;
    public YearRangeAttribute(int minYear) => _minYear = minYear;

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is int year && (year < _minYear || year > DateTime.Now.Year))
        {
            return new ValidationResult(
                $"Поле «{context.DisplayName}» має бути від {_minYear} до {DateTime.Now.Year}.");
        }
        return ValidationResult.Success;
    }
}

public class Album
{
    public int Id { get; set; }

    [Display(Name = "Назва альбому")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "{0} має містити від {2} до {1} символів.")]
    public string Title { get; set; } = "";

    [Display(Name = "Рік випуску")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [YearRange(1900)]
    public int Year { get; set; }

    [Display(Name = "Кількість треків")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [Range(1, 200, ErrorMessage = "{0} має бути від {1} до {2}.")]
    public int TrackCount { get; set; } = 10;

    [Display(Name = "Жанр")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    public string Genre { get; set; } = "";

    [Display(Name = "Ціна, грн")]
    [Required(ErrorMessage = "Вкажіть ціну.")]
    [Range(1.00, 10000.00, ErrorMessage = "Ціна має бути від {1} до {2} грн.")]
    [DisplayFormat(DataFormatString = "{0:N2} грн")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Display(Name = "Виконавець")]
    public int ArtistId { get; set; }

    public Artist? Artist { get; set; }

    [Timestamp]
    public byte[]? RowVersion { get; set; }
}