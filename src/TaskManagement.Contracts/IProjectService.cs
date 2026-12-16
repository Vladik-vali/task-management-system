using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Contracts.Entities;

namespace TaskManagement.Contracts;

public interface IProjectService
{
    Task<IEnumerable<Project>> GetProjectsAsync();
    Task<Project?> GetProjectByIdAsync(Guid id);
    Task<Project> CreateProjectAsync(Project project);
    Task<bool> UpdateProjectAsync(Guid id, Project updatedProject);
    Task<bool> DeleteProjectAsync(Guid id);
    Task<bool> ArchiveProjectAsync(Guid id);
    Task<bool> CompleteProjectAsync(Guid id);
}
