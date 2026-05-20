using System.ComponentModel.DataAnnotations;

namespace TouristGuide.Models;

public class City
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Region { get; set; } = string.Empty;

    public int Population { get; set; }

    [Required]
    public string History { get; set; } = string.Empty;

    [Display(Name = "Герб")]
    public string CoatOfArmsUrl { get; set; } = string.Empty;

    [Display(Name = "Фотография")]
    public string PhotoUrl { get; set; } = string.Empty;

    public ICollection<Attraction> Attractions { get; set; } = new List<Attraction>();
}
