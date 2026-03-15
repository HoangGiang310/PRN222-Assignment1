using FUNewsManagement.Data.Entities;
using FUNewsManagement.Repositories.Interfaces;
using FUNewsManagement.Services.Interfaces;

namespace FUNewsManagement.Services.Implementations;

public class TagService : ITagService
{
    private readonly ITagRepository _repo;

    public TagService(ITagRepository repo)
    {
        _repo = repo;
    }

    public Task<List<Tag>> GetAllAsync() => _repo.GetAllAsync();
}

