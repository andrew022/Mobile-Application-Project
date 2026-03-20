using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GroupFinderApi.Models
{
    [Table("users")]
    public class User
    {
        [Key]
        public int id { get; set; }
        [Required, Column("username")]
        public  required string userName { get; set; }
        [Required, Column("passwordhash")]
        public string passwordHash { get; set; } = "";
        [Required, EmailAddress, Column("email")]
        public required string email { get; set; }
        [Column("createdate")]
        public DateTime createDate { get; set; }
        [Column("updatedate")]
        public DateTime updateDate { get; set; } = DateTime.Now;
    }
}
