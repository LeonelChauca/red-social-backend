using Microsoft.EntityFrameworkCore;
using red_social_backend.Core.Domain.Entities;
using red_social_backend.Infrastructure.Data;

namespace Core.Domain.Interfaces
{
    public class PersonRepository: IPersonRepository
    {
        private readonly AppDbContext _context;

        public PersonRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Persona persona)
        {
            await _context.Personas.AddAsync(persona);
            await _context.SaveChangesAsync();
        }


        public async Task<Persona?> GetByIdAsync(Guid id)
        {
            return await _context.Personas.FindAsync(id);
        }


        public async Task<List<Persona>> GetAll()
        {
            return await _context.Personas
                .Include(p => p.User)
                .ToListAsync();
        }

    }
}