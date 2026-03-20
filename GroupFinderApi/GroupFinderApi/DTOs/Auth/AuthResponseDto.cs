using GroupFinderApi.DTOs.Users;
using GroupFinderApi.Models;
using System.Security.Cryptography.X509Certificates;

namespace GroupFinderApi.DTOs.Auth
{
    public class AuthResponseDto
    {
        public UserDto user { get; set; } = null!;
        public string token { get; set; } = null!;
    }
}
