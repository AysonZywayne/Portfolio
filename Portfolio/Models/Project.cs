using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models;

public class Project
{
    public long ProjectId { get; set; }

    [Required]
    public long CourseId { get; set; }
    public string? CourseCode { get; set; } // Useful for displaying in lists

    [Required]
    public string Title { get; set; } = "";

    [Required]
    public string Description { get; set; } = "";

    [RegularExpression(@"^https?://(www\.)?(youtube\.com|youtu\.be)/.+$", ErrorMessage = "Enter a valid YouTube link.")]
    public string? VideoUrl { get; set; }

    // Holds one image URL per line from the form textarea
    public string? ImageUrlsText { get; set; }
    public List<ProjectImage> Images { get; set; } = new();
}
