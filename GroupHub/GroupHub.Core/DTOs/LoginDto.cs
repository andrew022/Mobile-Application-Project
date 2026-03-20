using System;
using System.Collections.Generic;
using System.Text;

namespace AppProject.DTOs
{
    public class LoginDto
    {
        public required string userNameOrEmail { get; set; }
        public required string password { get; set; }
    }
}
