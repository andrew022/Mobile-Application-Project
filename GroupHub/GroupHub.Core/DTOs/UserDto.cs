

using System;
using System.Collections.Generic;
using System.Text;

namespace AppProject.DTOs
{
    public class UserDto
    {
        public int id { get; set; }
        public string userName { get; set; } = null!;
        public string email { get; set; } = null!;
        public DateTime createDate { get; set; }
        public DateTime updateDate { get; set; }

    }
}
