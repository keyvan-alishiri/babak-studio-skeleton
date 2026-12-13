using Microsoft.AspNetCore.Mvc;
using BabakStudio.Application.Services;
using BabakStudio.Core.Entities;

namespace BabakStudio.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(IProjectService projectService, ILogger<ProjectsController> logger)
    {
        _projectService = projectService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Project>>> GetAllProjects()
    {
        try
        {
            var projects = await _projectService.GetAllProjectsAsync();
            return Ok(projects);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching projects");
            return StatusCode(500, new { error = "خطا در دریافت پروژه‌ها" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Project>> GetProjectById(int id)
    {
        try
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
                return NotFound(new { error = $"پروژه {id} یافت نشد" });

            return Ok(project);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching project");
            return StatusCode(500, new { error = "خطا در دریافت پروژه" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<Project>> CreateProject([FromBody] CreateProjectRequest request)
    {
        try
        {
            var project = await _projectService.CreateProjectAsync(request.Name, request.Description);
            return CreatedAtAction(nameof(GetProjectById), new { id = project.Id }, project);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating project");
            return StatusCode(500, new { error = "خطا در ایجاد پروژه" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(int id, [FromBody] UpdateProjectRequest request)
    {
        try
        {
            await _projectService.UpdateProjectAsync(id, request.Name, request.Description);
            return Ok(new { message = "پروژه به‌روزرسانی شد" });
        }
        catch (InvalidOperationException)
        {
            return NotFound(new { error = $"پروژه {id} یافت نشد" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating project");
            return StatusCode(500, new { error = "خطا در به‌روزرسانی پروژه" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        try
        {
            await _projectService.DeleteProjectAsync(id);
            return Ok(new { message = "پروژه حذف شد" });
        }
        catch (InvalidOperationException)
        {
            return NotFound(new { error = $"پروژه {id} یافت نشد" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting project");
            return StatusCode(500, new { error = "خطا در حذف پروژه" });
        }
    }
}

public record CreateProjectRequest(string Name, string Description);
public record UpdateProjectRequest(string Name, string Description);
