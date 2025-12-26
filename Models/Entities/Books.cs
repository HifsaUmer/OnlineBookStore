using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineBookStore.Models.Entities
{
    [Table("Books")]
    public class Books
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("Title")]
        public string Title { get; set; }
        [Column("AuthorId")]
         public Authors Authors { get; set; }
        public int AuthorId { get; set; }

        [Column("GenreId")]
         public genres Genres { get; set; }
        public string GenreId { get; set; }

        [Column("Price")]
        public decimal Price { get; set; }

        [Column("Stock")]
        public int Stock { get; set; }

        [Column("Created")]
        public DateTime Created { get; set; } = DateTime.Now;

    }
}
