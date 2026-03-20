using System.ComponentModel.DataAnnotations;

namespace GroupFinderApi.DTOs.Users
{
    public class UpdateUserDto
    {
        [Required]
        public required string userName { get; set; }
        [Required, EmailAddress]
        public required string email { get; set; }
        public DateTime updateDate { get; set; }
    }
}
