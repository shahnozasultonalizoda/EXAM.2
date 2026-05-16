using Domain.DTOs;
using Domain.Models;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/workspaces")]

public class WorkspaceController(IWorkspaceService workspaceService) 
{
    [HttpPost]
    public async Task<bool> AddWorkspaceAsync(WorkspaceDto workspaceDto)
    {
        return await workspaceService.AddWorkspaceAsync(workspaceDto);
    }

    [HttpGet]

    public async Task<List<Workspace>> GetWorkspacesAsync()
    {
        return await workspaceService.GetWorkspacesAsync();
    }

}
