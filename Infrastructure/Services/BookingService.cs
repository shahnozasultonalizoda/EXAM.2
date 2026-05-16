using Dapper;
using Domain.DTOs;
using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Interfaces.Data;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class BookingService(DataContext context, ILogger<BookingService> logger) : IBookingService
{
    public async Task<bool> CreateBookingAsync(CreateBookingDto bookingDto)
    {
        logger.LogInformation("Add Bokking started");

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

        if (bookingDto.StartTime >= bookingDto.EndTime)
        {
            logger.LogWarning("Start time must be less than end time");
            return false;
        }

        var checkCompany = "select * from companies where id = @CompanyId";
        var company = await connection.QueryFirstOrDefaultAsync(checkCompany, new { bookingDto.CompanyId });
        if (company == null)
        {
            logger.LogWarning("Company with {id}  not found" , bookingDto.CompanyId);
            return false;
        }


        var checkWorkspace = "select * from workspaces where id = @WorkspaceId";
        var workspace = await connection.QueryFirstOrDefaultAsync(checkWorkspace, new { bookingDto.WorkspaceId });
        if (workspace == null)
        {
            logger.LogWarning("Workspace with {id}  not found" , bookingDto.WorkspaceId);
            return false;
        }

        var sql = @"insert into bookings(CompanyId , WorkspaceId , BookingDate , StartTime , EndTime)
                values(@CompanyId , @WorkspaceId , @BookingDate , @StartTime , @EndTime)";

        try
        {
            await connection.ExecuteAsync(sql, bookingDto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create Booking");
            return false;
        }

        logger.LogInformation("Booking added successfully");
        return true;

    }

    public async Task<List<Booking>> GetBookingsByDateAsync(DateTime date)
    {

        logger.LogInformation("Get booking by date started");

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


        var sql = "select * from bookings where BookingDate = @date";

        try
        {

            var res = await connection.QueryAsync<Booking>(sql, new { date });
            logger.LogInformation("Get bookings by date successfully");
            return res.ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get bookings by date");
            throw;
        }

    }

    public async Task<BookingStatisticsDto?> GetBookingStatisticsAsync()
    {
        logger.LogInformation("Get BookingStatistics  started");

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


        var sql = "select  Count(*) as TotalBookings , sum(totalprice)  as TotalAmount , (select count(*) from companies) as TotalCompanies   from bookings";

        try
        {

            var res = await connection.QueryFirstOrDefaultAsync<BookingStatisticsDto>(sql);
            logger.LogInformation("Get BookingStatistics successfully");
            return res;
            
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get BookingStatistics ");
            throw;
        }

        
        
    }


    public async Task<List<Booking>> GetCompanyBookingsAsync(int companyId)
    {
        logger.LogInformation("Get CompanyBooking  started");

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

        var sql = "select * from bookings where companyId = @companyId";
        try
        {
            var res = await connection.QueryAsync<Booking>(sql, new { companyId });

            logger.LogInformation("Get company bookings successfully");
            return res.ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get companies bookings");
            throw;
        }


    }

    public async Task<bool> UpdateBookingStatusAsync(int id, string status)
    {
        logger.LogInformation("Update Booking Status started");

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

        var checkSql = "select * from bookings where id = @id";
        var existing = await connection.QueryFirstOrDefaultAsync(checkSql, new { id });
        if (existing == null)
        {
            logger.LogWarning("Booking with id not found");
            return false;
        }

        var sql = "update bookings set status = @status where id = @id";
        try
        {
            await connection.ExecuteAsync(sql, new { id, status });
            logger.LogInformation("Booking status updated successfully");
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to update booking status");
            return false;
        }
    }

}
