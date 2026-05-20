using System.ComponentModel.DataAnnotations;

namespace TouristGuide.Models;

public class Attraction
{
    public int Id { get; set; }

    public int CityId { get; set; }

    public City? City { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string ShortDescription { get; set; } = string.Empty;

    [Required]
    public string History { get; set; } = string.Empty;

    [Display(Name = "Фотография")]
    public string PhotoUrl { get; set; } = string.Empty;

    [Display(Name = "Часы работы")]
    public string OpeningHours { get; set; } = string.Empty;

    [Display(Name = "Стоимость посещения")]
    public string TicketPrice { get; set; } = string.Empty;
}
