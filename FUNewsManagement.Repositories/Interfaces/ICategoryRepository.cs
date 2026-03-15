using FUNewsManagement.Data.Entities;

namespace FUNewsManagement.Repositories.Interfaces;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(short id);
    Task<List<Category>> SearchAsync(string? q);
    Task CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task<bool> CanDeleteAsync(short id);
    Task DeleteAsync(short id);
}

