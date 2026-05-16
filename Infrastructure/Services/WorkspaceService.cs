using Dapper;
using Domain.DTOs;
using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Interfaces.Data;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class WorkspaceService(DataContext context, ILogger<WorkspaceService> logger) : IWorkspaceService
{
    public async Task<bool> AddWorkspaceAsync(WorkspaceDto workspaceDto)
    {
        logger.LogInformation("Add Workspace started");

        using var connection = context.GetConnection();

        try
        {
            connection.Open();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to open connection");
            return false;
        }

        if (string.IsNullOrWhiteSpace(workspaceDto.Name))
        {
            logger.LogWarning("Workspace name is empty");
            return false;
        }

        var checkRoom = "select * from rooms where id = @RoomId";
        var room = await connection.QueryFirstOrDefaultAsync(checkRoom, new { workspaceDto.RoomId });
        if (room == null)
        {
            logger.LogWarning("Room with id not found");
            return false;
        }

        var sql = @"insert into  workspaces(RoomId , Name , Type)
                    values(@RoomId , @Name , @Type)";
        try
        {
            await connection.ExecuteAsync(sql, workspaceDto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create workspace");
            return false;
        }

        logger.LogInformation("workspace added successfully");
        return true;

    }

    public async Task<List<Workspace>> GetWorkspacesAsync()
    {
        logger.LogInformation("Get Workspace started");

        using var connection = context.GetConnection();

        try
        {
            connection.Open();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to open connection");
            throw;
        }


        var sql = "select * from workspaces";
        try
        {
            var res = await connection.QueryAsync<Workspace>(sql);
            logger.LogInformation("Get Workspaces successfully");
            return res.ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex , "Failed to get Workspaces");
            throw;
        }
    }

}
