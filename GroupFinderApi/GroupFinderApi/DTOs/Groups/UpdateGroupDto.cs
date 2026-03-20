using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GroupFinderApi.DTOs.Groups
{
    public class UpdateGroupDto
    {
        
        public required string game { get; set; }
        public required string title { get; set; }
        public required string description { get; set; }
        public int maxMembers { get; set; }
        public required string region { get; set; }
        public required string platform { get; set; }
        public bool active { get; set; }
        public DateTime updateDate { get; set; }
    }
}
