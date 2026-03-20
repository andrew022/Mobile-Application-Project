using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GroupFinderApi.Models
{
    [Table("groupmembers")]
    public class JoinGroup
    {
        [Key, Column("id")]
        public int id { get; set; }
        [Column("groupid")]
        public int groupId { get; set; }
        [Column("userid")]
        public int userId { get; set; }
        [Column("username")]
        public string? userName { get; set; }
    }
}
