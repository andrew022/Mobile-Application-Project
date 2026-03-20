using System.ComponentModel.DataAnnotations;

namespace GroupFinderApi.DTOs.Auth
{
    public class LoginDto
    {
        [Required]
        public required string userNameOrEmail { get; set; }
        [Required]
        public required string password { get; set; }
    }
}
