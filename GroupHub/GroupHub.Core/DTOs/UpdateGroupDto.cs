using System;
using System.Collections.Generic;
using System.Text;

namespace GroupHub.DTOs
{
    public class UpdateGroupDto
    {
        public string game { get; set; } = null!;
        public string title { get; set; } = null!;
        public string description { get; set; } = null!;
        public int maxMembers { get; set; }
        public string region { get; set; } = null!;
        public string platform { get; set; } = null!;
        public bool active { get; set; }
        public DateTime updateDate { get; set; }
    }
}
