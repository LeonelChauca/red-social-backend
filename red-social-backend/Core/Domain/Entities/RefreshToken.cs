using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace red_social_backend.Core.Domain.Entities
{
    [Table("RefreshTokens")]
    public class RefreshToken
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public Guid Id { get; set; }

        [Column("Token")]
        public required string Token { get; set; }

        [Column("Created_at")]
        public DateTime CreatedAt { get; set; }= DateTime.UtcNow;

        [Column("Expires_at")]
        public DateTime ExpiresAt { get; set; }

        [Column("Is_revoked")]
        public bool IsRevoked { get; set; }=false;

        [Column("User_id")]
        public Guid UserId { get; set; }

        public User? User { get; set; }
    }
}
