using FUNewsManagement.Data.Dao;
using FUNewsManagement.Data.Entities;
using FUNewsManagement.Repositories.Interfaces;

namespace FUNewsManagement.Repositories.Implementations;

public class TagRepository : ITagRepository
{
    public Task<List<Tag>> GetAllAsync() => TagDao.Instance.GetAllAsync();
}

