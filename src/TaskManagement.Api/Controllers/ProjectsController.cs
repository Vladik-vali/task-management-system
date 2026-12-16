using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TaskManagement.Contracts;
using TaskManagement.Contracts.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TaskManagement.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Project>>> GetProjects()
    {
        return Ok(await _projectService.GetProjectsAsync());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<Project>> CreateProject([FromBody] CreateProjectRequest request)
    {
        var project = new Project
        {
            Title = request.Title,
            Description = request.Description ?? string.Empty
        };

        try
        {
            var created = await _projectService.CreateProjectAsync(project);
            return Ok(created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(Guid id, [FromBody] CreateProjectRequest request)
    {
        var project = new Project
        {
            Title = request.Title,
            Description = request.Description ?? string.Empty
        };

        try
        {
            var result = await _projectService.UpdateProjectAsync(id, project);
            return result ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(Guid id)
    {
        var result = await _projectService.DeleteProjectAsync(id);
        return result ? NoContent() : NotFound();
    }

    [HttpPost("{id}/archive")]
    public async Task<IActionResult> ArchiveProject(Guid id)
    {
        var result = await _projectService.ArchiveProjectAsync(id);
        return result ? NoContent() : NotFound();
    }

    [HttpPost("{id}/complete")]
    public async Task<IActionResult> CompleteProject(Guid id)
    {
        var result = await _projectService.CompleteProjectAsync(id);
        return result ? NoContent() : NotFound();
    }
}
