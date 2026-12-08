using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers;

[Authorize]
public class CourseController : Controller
{

    private readonly CourseRepository _course;
    // ASP.NET Core hands in the repository, because Program.cs registered it.
    public CourseController(CourseRepository course)
    {
        _course = course;
    }

    // GET /Course : the list of course.
    public async Task<IActionResult> Index()
    {
        var course = await _course.GetAllAsync();
        return View(course); // Views/Books/Index.cshtml
    }

    // GET /Course/Create : an empty form.
    public IActionResult Create()
    {
        return View(new Course());
    }

    // POST /Courses/Create : the form was submitted.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course course)
    {
        if (!ModelState.IsValid) // a required field or regex/range rule failed
        {
            return View(course);
        }

        try
        {
            await _course.AddAsync(course);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            switch (ex.SqlState)
            {
                case "23505":
                    ModelState.AddModelError(nameof(course.CourseCode), "A course with this code already exists.");
                    break;
                case "23514":
                    ModelState.AddModelError("", "Input failed a database check rule (e.g., invalid units).");
                    break;
                default:
                    ModelState.AddModelError("", $"Database error: {ex.MessageText}");
                    break;
            }
            return View(course);
        }
    }
    // GET /Courses/Edit/5 : the form, filled with course 5.
    public async Task<IActionResult> Edit(long id)
    {
        var course = await _course.GetByIdAsync(id);
        if (course == null)
        {
            return NotFound();
        }
        return View(course);
    }
    // POST /Courses/Edit/5 : the changed form was submitted.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Course course)
    {
        if (!ModelState.IsValid)
        {
            return View(course);
        }

        try
        {
            await _course.UpdateAsync(course);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            switch (ex.SqlState)
            {
                case "23505":
                    ModelState.AddModelError(nameof(course.CourseCode), "A course with this code already exists.");
                    break;
                case "23514":
                    ModelState.AddModelError("", "Input failed a database check rule (e.g., invalid units).");
                    break;
                default:
                    ModelState.AddModelError("", $"Database error: {ex.MessageText}");
                    break;
            }
            return View(course);
        }
    }

    // GET /Course/Delete/5 : ask "are you sure?"
    public async Task<IActionResult> Delete(long id)
    {
        var course = await _course.GetByIdAsync(id);
        if (course == null)
        {
            return NotFound();
        }
        return View(course);
    }

    // POST /Courses/Delete/5 : the delete was confirmed.
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        try
        {
            await _course.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex) when (ex.SqlState == "23503")
        {
            var course = await _course.GetByIdAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            ModelState.AddModelError("", "Cannot delete this course because it still has projects assigned to it (Foreign Key 23503).");
            return View(course);
        }
    }

}