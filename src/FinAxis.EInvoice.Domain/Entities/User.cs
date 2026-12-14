using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinAxis.EInvoice.Domain.Entities
{
    [Table("users", Schema = "public")]
    public class User
    {
        [Key]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        [Column("username")]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        [Column("full_name")]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Column("password_hash")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        [Column("role")]
        public string Role { get; set; } = "User";

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("tenant_id")]
        public Guid TenantId { get; set; }
    }

    public record CreateUserDto(
        Guid TenantId,
        string Username,
        string FullName,
        string Email,
        string Password,
        string Role = "User"
    );

    public record UpdateUserDto(
        int UserId,
        string FullName,
        string Email,
        string Role,
        bool IsActive
    );

    public record UserDto(
        int UserId,
        string Username,
        string FullName,
        string Email,
        string Role,
        bool IsActive,
        DateTime CreatedAt
    );

    public record LoginDto(string Username, string Password);

    public record LoginResponseDto(
        string Token,
        DateTime ExpiresAt,
        int UserId,
        string Username,
        string FullName,
        string Role
    );

    public static class UserMappingExtensions
    {
        public static UserDto ToDto(this User user) => new(
            user.UserId,
            user.Username,
            user.FullName,
            user.Email,
            user.Role,
            user.IsActive,
            user.CreatedAt
        );
    }
}