using System.ComponentModel.DataAnnotations;

namespace GroupFinderApi.DTOs.Auth
{
    public class UserRegisterDto
    {
        [Required]
        public required string userName { get; set; }
        [Required, EmailAddress]
        public required string email { get; set; }
        [Required]
        public string password { get; set; } = "";
    }
}
