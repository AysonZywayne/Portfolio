namespace Portfolio.Models;

public class PortfolioViewModel
{
    public List<Course> Courses { get; set; } = new();
    public List<Project> Projects { get; set; } = new();
}
