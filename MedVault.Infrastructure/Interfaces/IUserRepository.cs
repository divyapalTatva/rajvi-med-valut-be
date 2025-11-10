using MedVault.Domain.Models;

namespace MedVault.Infrastructure.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetUserByCredentials(string username, string password);
    }
}
