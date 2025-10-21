using red_social_backend.Core.Domain.interfaces;
using Bcrypt = BCrypt.Net.BCrypt;
namespace red_social_backend.Infrastructure.Security
{
    public class BcryptPasswordHasher:IPasswordHasher
    {
        public string HashPassword(string password)
        {
            return Bcrypt.HashPassword(password);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            return Bcrypt.Verify(password, hashedPassword);
        }
    }
}
