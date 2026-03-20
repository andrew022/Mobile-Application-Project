using System;
using System.Collections.Generic;
using System.Text;

namespace GroupHub.DTOs
{
    public class JoinGroupDto
    {
        public required int groupId { get; set; }
        public required int userId { get; set; }
        public string? userName { get; set; }
    }
}
