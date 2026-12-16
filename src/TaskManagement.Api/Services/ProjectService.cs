using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Contracts;
using TaskManagement.Contracts.Entities;

namespace TaskManagement.Api.Services;

public class ProjectService : IProjectService
{
    private readonly AppDbContext _context;

    public ProjectService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Project>> GetProjectsAsync()
    {
        return await _context.Projects.ToListAsync();
    }

    public async Task<Project?> GetProjectByIdAsync(Guid id)
    {
        return await _context.Projects.FindAsync(id);
    }

    public async Task<Project> CreateProjectAsync(Project project)
    {
        var exists = await _context.Projects
            .AnyAsync(p => p.Title.ToLower() == project.Title.ToLower());
        if (exists)
            throw new InvalidOperationException("Проект с таким названием уже существует.");

        project.Id = Guid.NewGuid();
        project.CreatedAt = DateTime.UtcNow;

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task<bool> UpdateProjectAsync(Guid id, Project updatedProject)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return false;

        // Проверка дубликата названия
        var exists = await _context.Projects
            .AnyAsync(p => p.Id != id && p.Title.ToLower() == updatedProject.Title.ToLower());
        if (exists)
            throw new InvalidOperationException("Проект с таким названием уже существует.");

        project.Title = updatedProject.Title;
        project.Description = updatedProject.Description;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteProjectAsync(Guid id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return false;

        var tasks = await _context.Tasks.Where(t => t.ProjectId == id).ToListAsync();
        if (tasks.Any())
            _context.Tasks.RemoveRange(tasks);

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ArchiveProjectAsync(Guid id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return false;
        project.Status = "Archived";
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CompleteProjectAsync(Guid id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return false;
        project.Status = "Completed";
        await _context.SaveChangesAsync();
        return true;
    }
}
