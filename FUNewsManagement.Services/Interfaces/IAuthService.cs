using FUNewsManagement.Services.Models;

namespace FUNewsManagement.Services.Interfaces;

public interface IAuthService
{
    Task<AppUser?> LoginAsync(string email, string password);
}

