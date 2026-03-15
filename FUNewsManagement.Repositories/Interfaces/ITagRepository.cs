using FUNewsManagement.Data.Entities;

namespace FUNewsManagement.Repositories.Interfaces;

public interface ITagRepository
{
    Task<List<Tag>> GetAllAsync();
}

