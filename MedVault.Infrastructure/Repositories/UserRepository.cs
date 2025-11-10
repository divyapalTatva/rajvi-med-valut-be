using MedVault.Domain.Models;
using MedVault.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MedVault.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly MedVaultContext _context;

        public UserRepository(MedVaultContext context)
        {
            _context = context;
        }
        public async Task<User> GetUserByCredentials(string username, string password)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Email.Equals(username) && x.PasswordHash.Equals(password) && x.IsActive == true) ?? null;
        }
    }
}
