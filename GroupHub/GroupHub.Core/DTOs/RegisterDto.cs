using System;
using System.Collections.Generic;
using System.Text;

namespace AppProject.DTOs
{
    public class RegisterDto
    {
        public string userName { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
    }
}
