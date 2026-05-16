using Domain.DTOs;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;


[ApiController]
[Route("api/companies")]

public class CompanyController(ICompanyService companyService) 
{
    [HttpPost]
    public async Task<bool> AddCompanyAsync(CompanyDto companyDto)
    {
        return await companyService.AddCompanyAsync(companyDto);
    }

    [HttpDelete("{id:int}")]

    public async Task<bool> DeleteCompanyAsync(int id)
    {
        return await companyService.DeleteCompanyAsync(id);
    }

    [HttpGet]

    public async Task<List<CompanyDto>> GetCompaniesAsync()
    {
        return await companyService.GetCompaniesAsync();
    }

    [HttpGet("{id:int}")]

    public async Task<CompanyDto?> GetCompanyByIdAsync(int id)
    {
        return await companyService.GetCompanyByIdAsync(id);
    }

    [HttpPut("{id:int}")]

    public async Task<bool> UpdateCompanyAsync(int id, CompanyDto companyDto)
    {
        return await companyService.UpdateCompanyAsync(id  , companyDto);
    }

}
