using Dapper;
using Domain.DTOs;
using Infrastructure.Interfaces;
using Infrastructure.Interfaces.Data;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class CompanyService(DataContext context, ILogger<CompanyService> logger) : ICompanyService
{
    public async Task<bool> AddCompanyAsync(CompanyDto companyDto)
    {
        logger.LogInformation("Adding Company started");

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

        if (string.IsNullOrWhiteSpace(companyDto.Name))
        {
            logger.LogError("Company name is empty");
            return false;
        }

        var checkName = "select * from companies where Name = @Name";
        var existing = await connection.QueryFirstOrDefaultAsync(checkName, new { companyDto.Name });
        if (existing != null)
        {
            logger.LogWarning("Company Name already exists");
            return false;
        }

        var checkEmail = "select * from companies where Email = @Email";
        var existing1 = await connection.QueryFirstOrDefaultAsync(checkEmail, new { companyDto.Email });
        if (existing1 != null)
        {
            logger.LogWarning("Company Email already exists");
            return false;
        }

        var checkPhone = "select * from companies where Phone = @Phone";
        var existing2 = await connection.QueryFirstOrDefaultAsync(checkPhone, new { companyDto.Phone });
        if (existing2 != null)
        {
            logger.LogWarning("Company Phone already exists");
            return false;
        }

        var sql = @"insert into companies(Name, Phone, Email)
                    values(@Name, @Phone, @Email)";
        try
        {
            await connection.ExecuteAsync(sql, companyDto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create company");
            return false;
        }

        logger.LogInformation("Company added successfully");
        return true;
    }

    public async Task<bool> DeleteCompanyAsync(int id)
    {
        logger.LogInformation("Adding Company started");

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

        var checkId = "select * from companies where Id = @id";
        var existing = await connection.QueryFirstOrDefaultAsync(checkId, new { id = @id });
        if (existing == null)
        {
            logger.LogWarning("Company with id not found");
            return false;
        }

        var sql = "delete from companies where id = @id";
        try
        {
            await connection.ExecuteAsync(sql, new { id });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete company");
            return false;
        }

        logger.LogInformation("Delete company successfully");
        return true;
    }

    public async Task<List<CompanyDto>> GetCompaniesAsync()
    {
        logger.LogInformation("Get Companies started");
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

        var sql = "select * from companies";
        try
        {
            var res = await connection.QueryAsync<CompanyDto>(sql);

            logger.LogInformation("Get companies successfully");

            return res.ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get companies");
            throw;
        }
    }

    public async Task<CompanyDto?> GetCompanyByIdAsync(int id)
    {
        logger.LogInformation("Get Company By Id started");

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

        var sql = "select * from companies where id = @id";
        var res = await connection.QueryFirstOrDefaultAsync<CompanyDto?>(sql, new { id });

        if (res == null)
        {
            logger.LogWarning("Company with id {Id} not found", id);
            return null;
        }

        logger.LogInformation("Get company successfully");
        return res;
    }

    public async Task<bool> UpdateCompanyAsync(int id, CompanyDto companyDto)
    {
        logger.LogInformation("Update Company By Id started");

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

        if (string.IsNullOrWhiteSpace(companyDto.Name))
        {
            logger.LogError("Company name is empty");
            return false;
        }

        var checkId = "select * from companies where Id = @id";
        var existing = await connection.QueryFirstOrDefaultAsync(checkId, new { id = @id });
        if (existing == null)
        {
            logger.LogWarning("Company with id not found");
            return false;
        }

        var sql = @"update companies set
                    Name = @Name,
                    Phone = @Phone,
                    Email = @Email
                    where id = @id ";
        try
        {
            await connection.ExecuteAsync(sql , new{id , companyDto.Name , companyDto.Phone , companyDto.Email});
        }
        catch (Exception ex)
        {
            logger.LogError(ex , "Failed to update company");
            return false;
        }

        logger.LogInformation("Update company successfully");
        return true;
    }

}
