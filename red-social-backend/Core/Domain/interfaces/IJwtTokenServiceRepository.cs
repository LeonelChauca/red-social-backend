namespace red_social_backend.Core.Domain.interfaces
{
    public interface IJwtTokenServiceRepository
    {
        string generateAccessToken(Guid userId, string nombreUsuario);

        bool validateAccessToken(string token);
    }
}
