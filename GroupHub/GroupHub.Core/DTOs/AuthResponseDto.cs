using System;
using System.Collections.Generic;
using System.Text;

namespace AppProject.DTOs
{
    public class AuthResponseDto
    {
        public string token { get; set; } = null!;
        public UserDto user { get; set; } = null!;
    }
}
