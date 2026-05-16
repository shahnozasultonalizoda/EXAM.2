using Domain.DTOs;
using Domain.Models;

namespace Infrastructure.Interfaces;

public interface IWorkspaceService
{
    Task<List<Workspace>> GetWorkspacesAsync();
    Task<bool> AddWorkspaceAsync(WorkspaceDto workspaceDto);
}
