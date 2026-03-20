using System;
using System.Collections.Generic;
using System.Text;

namespace GroupHub.DTOs
{
    public class GroupMembersDto
    {
        public int groupId { get; set; }
        public string userName { get; set; } = null!;
    }
}
