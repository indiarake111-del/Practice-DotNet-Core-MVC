using System.ComponentModel.DataAnnotations;

namespace FirstDotNetApi.DTOs
{
    public class UpdateUserDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Range(18, 60)]
        public int Age { get; set; }
    }
}