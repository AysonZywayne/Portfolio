using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers;

[Authorize]
public class ProjectsController : Controller
{
    private readonly ProjectRepository _projects;
    private readonly CourseRepository _courses;
    private readonly ProjectImageRepository _images;

    public ProjectsController(
        ProjectRepository projects,
        CourseRepository courses,
        ProjectImageRepository images)
    {
        _projects = projects;
        _courses = courses;
        _images = images;
    }

    // READ: List all projects (GET /Projects) - Protected by [Authorize]
    public async Task<IActionResult> Index()
    {
        var projects = await _projects.GetAllAsync();
        return View(projects);
    }

    // VIEWER (Read-Only): Open to everyone without logging in (GET /Projects/Details/5)
    [AllowAnonymous]
    public async Task<IActionResult> Details(long id)
    {
        var project = await _projects.GetByIdAsync(id);
        if (project == null)
        {
            return NotFound();
        }

        // Load the project's images and parent course info
        project.Images = await _images.GetByProjectIdAsync(id);
        var course = await _courses.GetByIdAsync(project.CourseId);
        project.CourseCode = course?.CourseCode;

        return View(project); // Looks for Views/Projects/Details.cshtml
    }

    // ADD: Show empty form (GET /Projects/Create)
    public async Task<IActionResult> Create()
    {
        ViewBag.Courses = await _courses.GetAllAsync();
        return View(new Project());
    }

    // ADD: Save new project + images in one transaction (POST /Projects/Create)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Project project)
    {
        var imageUrls = ParseAndValidateImageUrls(project.ImageUrlsText);

        if (!ModelState.IsValid)
        {
            ViewBag.Courses = await _courses.GetAllAsync();
            return View(project);
        }

        try
        {
            await _projects.AddWithImagesAsync(project, imageUrls);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            HandleDatabaseError(ex, project);
            ViewBag.Courses = await _courses.GetAllAsync();
            return View(project);
        }
    }

    // EDIT: Show filled form (GET /Projects/Edit/5)
    public async Task<IActionResult> Edit(long id)
    {
        var project = await _projects.GetByIdAsync(id);
        if (project == null)
        {
            return NotFound();
        }

        var images = await _images.GetByProjectIdAsync(id);
        project.ImageUrlsText = string.Join(Environment.NewLine, images.Select(i => i.ImageUrl));

        ViewBag.Courses = await _courses.GetAllAsync();
        return View(project);
    }

    // EDIT: Save changes + replace images in one transaction (POST /Projects/Edit/5)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Project project)
    {
        var imageUrls = ParseAndValidateImageUrls(project.ImageUrlsText);

        if (!ModelState.IsValid)
        {
            ViewBag.Courses = await _courses.GetAllAsync();
            return View(project);
        }

        try
        {
            await _projects.UpdateWithImagesAsync(project, imageUrls);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            HandleDatabaseError(ex, project);
            ViewBag.Courses = await _courses.GetAllAsync();
            return View(project);
        }
    }

    // DELETE: Show confirmation page (GET /Projects/Delete/5)
    public async Task<IActionResult> Delete(long id)
    {
        var project = await _projects.GetByIdAsync(id);
        if (project == null)
        {
            return NotFound();
        }
        return View(project);
    }

    // DELETE: Confirm deletion (POST /Projects/Delete/5)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        try
        {
            await _projects.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            var project = await _projects.GetByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            ModelState.AddModelError("", $"Unable to delete project ({ex.SqlState}): {ex.MessageText}");
            return View(project);
        }
    }

    // HELPERS: Line-by-line Regex validation & PostgreSQL error handling
    private List<string> ParseAndValidateImageUrls(string? rawText)
    {
        // Keep duplicates so PostgreSQL 23505 triggers and rolls back the transaction
        var imageUrls = (rawText ?? "")
            .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();

        foreach (var url in imageUrls)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(url, @"^https?://.+$"))
            {
                ModelState.AddModelError(nameof(Project.ImageUrlsText), $"Invalid image URL: {url}");
            }
        }

        return imageUrls;
    }

    private void HandleDatabaseError(PostgresException ex, Project project)
    {
        switch (ex.SqlState)
        {
            case "23503":
                ModelState.AddModelError(nameof(project.CourseId), "The selected course does not exist (Foreign Key 23503).");
                break;
            case "23505":
                ModelState.AddModelError(nameof(project.ImageUrlsText), "Duplicate image URL detected. Transaction rolled back—nothing was saved (Unique 23505).");
                break;
            case "23514":
                ModelState.AddModelError("", "A value failed a database check rule (Check 23514).");
                break;
            default:
                ModelState.AddModelError("", $"Database error ({ex.SqlState}): {ex.MessageText}");
                break;
        }
    }
}
