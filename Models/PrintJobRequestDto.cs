using System.ComponentModel.DataAnnotations;

namespace PrintjobAPI.Models
{
    public record PrintJobRequestDto
    {
        [Required, EmailAddress]
        public string Email { get; init; } = null!;

        [Required]
        public string PrintBody { get; init; } = null!;
    }
}
