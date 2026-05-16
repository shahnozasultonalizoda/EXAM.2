using Domain.DTOs;

namespace Infrastructure.Interfaces;

public interface ICompanyService
{
    public Task<List<CompanyDto>> GetCompaniesAsync();
    public Task<bool> AddCompanyAsync(CompanyDto companyDto);
    public Task<bool> UpdateCompanyAsync(int id , CompanyDto companyDto);
    public Task<CompanyDto?> GetCompanyByIdAsync(int id);
    public Task<bool> DeleteCompanyAsync(int id);
}
