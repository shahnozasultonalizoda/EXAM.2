using Dapper;
using Domain.DTOs;
using Infrastructure.Interfaces;
using Infrastructure.Interfaces.Data;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class RoomService(DataContext context, ILogger<RoomService> logger) : IRoomService
{
    public async Task<bool> AddRoomAsync(RoomDto roomDto)
    {
        logger.LogInformation("Adding room started");

        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (Exception ex)
        {
            logger.LogError(ex , "Failed to open connection");
            return false;
        }

        if (string.IsNullOrWhiteSpace(roomDto.Name))
        {
            logger.LogError("Room name is empty");
            return false;
        }

        var checkName = "select * from rooms where Name = @Name";
        var existing = await connection.QueryFirstOrDefaultAsync(checkName, new { roomDto.Name });
        if (existing != null)
        {
            logger.LogWarning("Room Name already exists");
            return false;
        }


        var sql = @"insert into rooms(Name, Capacity, PricePerHour)
                    values(@Name, @Capacity, @PricePerHour)";
        try
        {
            await connection.ExecuteAsync(sql, roomDto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to insert room");
            return false;
        }

        logger.LogInformation("room added successfully");
        return true;
    }

    public async Task<bool> DeleteRoomAsync(int id)
    {
        logger.LogInformation("Adding Room started");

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

        var checkId = "select * from rooms where Id = @id";
        var existing = await connection.QueryFirstOrDefaultAsync(checkId, new { id = @id });
        if (existing == null)
        {
            logger.LogWarning("Room with id not found");
            return false;
        }

        var sql = "delete from rooms where id = @id";
        try
        {
            await connection.ExecuteAsync(sql, new { id });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete Room");
            return false;
        }

        logger.LogInformation("Delete Room successfully");
        return true;
    }

    public async Task<RoomDto?> GetRoomByIdAsync(int id)
    {
       logger.LogInformation("Get Room By Id started");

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

        var sql = "select * from rooms where id = @id";
        var res = await connection.QueryFirstOrDefaultAsync<RoomDto?>(sql, new { id });

        if (res == null)
        {
            logger.LogWarning("Room with id {Id} not found", id);
            return null;
        }

        logger.LogInformation("Get Room successfully");
        return res;
    }

    public async Task<List<RoomDto>> GetRoomsAsync()
    {
        logger.LogInformation("Get rooms started");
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

        var sql = "select * from rooms";
        try
        {
            var res = await connection.QueryAsync<RoomDto>(sql);

            logger.LogInformation("Get rooms successfully");

            return res.ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get rooms");
            throw;
        }
    }

    public async Task<bool> UpdateRoomAsync(int id, RoomDto roomDto)
    {
        logger.LogInformation("Update Room By Id started");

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

        if (string.IsNullOrWhiteSpace(roomDto.Name))
        {
            logger.LogError("Room name is empty");
            return false;
        }

        var checkId = "select * from rooms where Id = @id";
        var existing = await connection.QueryFirstOrDefaultAsync(checkId, new { id = @id });
        if (existing == null)
        {
            logger.LogWarning("Room with id not found");
            return false;
        }

        var sql = @"update rooms set
                    Name = @Name,
                    Capacity = @Capacity,
                    PricePerHour = @PricePerHour
                    where id = @id ";
        try
        {
            await connection.ExecuteAsync(sql , new{id , roomDto.Name , roomDto.Capacity , roomDto.PricePerHour});
        }
        catch (Exception ex)
        {
            logger.LogError(ex , "Failed to update Room");
            return false;
        }

        logger.LogInformation("Update Room successfully");
        return true;
    }
    }


