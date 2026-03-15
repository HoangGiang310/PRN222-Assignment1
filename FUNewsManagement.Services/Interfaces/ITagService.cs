using FUNewsManagement.Data.Entities;

namespace FUNewsManagement.Services.Interfaces;

public interface ITagService
{
    Task<List<Tag>> GetAllAsync();
}

