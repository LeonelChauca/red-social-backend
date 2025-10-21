using red_social_backend.Core.Domain.Entities;

namespace Core.Domain.Interfaces
{
    public interface IPersonRepository
    {
        Task AddAsync(Persona person);
        Task<Persona?> GetByIdAsync(Guid id);
        Task<List<Persona>> GetAll();
        
    }
}