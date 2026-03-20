using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace GroupFinderApi.Models
{
    [Table("groups")]
    public class Group
    {
        [Key, Column("id")]
        public int groupId { get; set; }
        [Required, Column("created_user_id")]
        public int createUserId { get; set; }
        [Required, Column("created_by")]
        public required string createdBy { get; set; }
        [Required, Column("game")]
        public required string game { get; set; }
        [Required, Column("title")]
        public required string title { get; set; }
        [Required, Column("description")]
        public required string description { get; set; }
        [Required, Column("max_members")]
        public int maxMembers { get; set; }
        [Required, Column("current_members")]
        public int currentMembers { get; set; }
        [Required, Column("region")]
        public required string region { get; set; }
        [Required, Column("platform")]
        public required string platform { get; set; }
        [Required, Column("active")]
        public bool active { get; set; }
        [Required, Column("create_date")]
        public DateTime createDate { get; set; }
        [Required, Column("update_date")]
        public DateTime updateDate { get; set; }
    }
}
