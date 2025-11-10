using MedVault.Domain.DataModels.Response;
using MedVault.Domain.Models;
using MedVault.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MedVault.Infrastructure.Repositories
{
    public class CommonRepository : ICommonRepository
    {
        private MedVaultContext _context;
        public CommonRepository(MedVaultContext context)
        {
            _context = context;
        }
        public async Task<List<DoctorSpecializationResponse>> GetDoctorSpecializationsAsync()
        {
            return await _context.DoctorSpecializations
                .Select(x => new DoctorSpecializationResponse
                {
                    Id = x.Id,
                    Specialization = x.Specialization,
                }).ToListAsync();
        }
    }
}
