using System.ComponentModel.DataAnnotations;

namespace MusicStore.Models;

public class Artist
{
    public int Id { get; set; }

    [Display(Name = "Виконавець")]
    [Required(ErrorMessage = "Вкажіть ім'я виконавця.")]
    [StringLength(150)]
    public string Name { get; set; } = "";

    [Display(Name = "Країна")]
    [Required(ErrorMessage = "Вкажіть країну.")]
    [StringLength(100)]
    public string Country { get; set; } = "";

    public List<Album> Albums { get; set; } = new();
}