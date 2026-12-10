using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Contracts.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace TaskManagement.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProjectsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/projects
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Project>>> GetProjects()
    {
        return await _context.Projects.ToListAsync();
    }

    // POST: api/projects
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<Project>> CreateProject(Project project)
    {
        project.Id = Guid.NewGuid();
        project.CreatedAt = DateTime.UtcNow;
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return Ok(project);
    }

    // PUT: api/projects/{id} (ДЛЯ РЕДАКТИРОВАНИЯ)
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(Guid id, Project updatedProject)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null)
        {
            return NotFound();
        }

        project.Title = updatedProject.Title;
        project.Description = updatedProject.Description;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/projects/{id} (ДЛЯ УДАЛЕНИЯ)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(Guid id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null)
        {
            return NotFound();
        }

        // Сначала нужно удалить задачи этого проекта (если настроено каскадное удаление, это не обязательно, но лучше подстраховаться)
        var tasks = await _context.Tasks.Where(t => t.ProjectId == id).ToListAsync();
        if (tasks.Any())
        {
            _context.Tasks.RemoveRange(tasks);
        }

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
