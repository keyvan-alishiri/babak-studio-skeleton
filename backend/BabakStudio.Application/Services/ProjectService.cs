using BabakStudio.Core.Entities;
using BabakStudio.Infrastructure.Repositories;

namespace BabakStudio.Application.Services;

public interface IProjectService
{
    Task<IEnumerable<Project>> GetAllProjectsAsync();
    Task<Project?> GetProjectByIdAsync(int id);
    Task<Project> CreateProjectAsync(string name, string description);
    Task UpdateProjectAsync(int id, string name, string description);
    Task DeleteProjectAsync(int id);
}

public class ProjectService : IProjectService
{
    private readonly IRepository<Project> _repository;

    public ProjectService(IRepository<Project> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Project>> GetAllProjectsAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Project?> GetProjectByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Project> CreateProjectAsync(string name, string description)
    {
        var project = new Project
        {
            Name = name,
            Description = description,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        return await _repository.AddAsync(project);
    }

    public async Task UpdateProjectAsync(int id, string name, string description)
    {
        var project = await _repository.GetByIdAsync(id);
        if (project == null) throw new InvalidOperationException($"Project {id} not found");

        project.Name = name;
        project.Description = description;
        project.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(project);
    }

    public async Task DeleteProjectAsync(int id)
    {
        var project = await _repository.GetByIdAsync(id);
        if (project == null) throw new InvalidOperationException($"Project {id} not found");

        await _repository.DeleteAsync(project);
    }
}
