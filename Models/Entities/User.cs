using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineBookStore.Models.Entities
{
    [Table("Users")]
    public class User
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        [Key]
        public int Id { get; set; }
        [Column("Username")]
        public string Username { get; set; }
        [Column("PasswordHash")]
        public string PasswordHash { get; set; }
        [Column("Email")]
        public string Email { get; set; }
        [Column("Role")]
        public string Role { get; set; }
    }
}
