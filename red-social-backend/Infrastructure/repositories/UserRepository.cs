using red_social_backend.Core.Domain.Entities;
using red_social_backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Core.Domain.Interfaces
{
    public class UserRepository: IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<Boolean> IfExistUserName(string userName)
        {
            return await _context.Users.AnyAsync(u => u.NombreUsuario == userName);
        }

        public async Task<User?> GetByUserName(string userName)
        {
            return await _context.Users.Include(u => u.Persona)
                .FirstOrDefaultAsync(u => u.NombreUsuario == userName);
        }
    }
}