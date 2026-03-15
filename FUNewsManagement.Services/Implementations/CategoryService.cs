using FUNewsManagement.Data.Entities;
using FUNewsManagement.Repositories.Interfaces;
using FUNewsManagement.Services.Interfaces;

namespace FUNewsManagement.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;

    public CategoryService(ICategoryRepository repo)
    {
        _repo = repo;
    }

    public Task<List<Category>> SearchAsync(string? q) => _repo.SearchAsync(q);
    public Task<Category?> GetByIdAsync(short id) => _repo.GetByIdAsync(id);
    public Task CreateAsync(Category category) => _repo.CreateAsync(category);
    public Task UpdateAsync(Category category) => _repo.UpdateAsync(category);
    public Task<bool> CanDeleteAsync(short id) => _repo.CanDeleteAsync(id);
    public Task DeleteAsync(short id) => _repo.DeleteAsync(id);
}

