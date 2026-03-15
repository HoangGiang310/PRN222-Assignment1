using FUNewsManagement.Data.Entities;

namespace FUNewsManagement.Repositories.Interfaces;

public interface ISystemAccountRepository
{
    Task<SystemAccount?> FindByEmailPasswordAsync(string email, string password);
    Task<SystemAccount?> GetByIdAsync(short id);
    Task<List<SystemAccount>> SearchAsync(string? q);
    Task CreateAsync(SystemAccount account);
    Task UpdateAsync(SystemAccount account);
    Task DeleteAsync(short id);
}

