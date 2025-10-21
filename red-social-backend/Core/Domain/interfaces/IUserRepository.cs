using red_social_backend.Core.Domain.Entities;

namespace Core.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task AddAsync(User user);
        Task<User?> GetByIdAsync(Guid id);

        Task<Boolean> IfExistUserName(string userName);

        Task<User?> GetByUserName(string userName);
    }
}