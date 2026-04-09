using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartTaskApi.Models
{
    [Table("BookInventory")]
    public class BookInventory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BookID { get; set; }

        [Required]
        [MaxLength(255)]
        public string BookName { get; set; }

        [Required]
        [MaxLength(100)]
        public string Category { get; set; }

        [MaxLength(100)]
        public string? Genre { get; set; }

        public int? Year { get; set; }

        [Required]
        [MaxLength(255)]
        public string Author { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Price { get; set; }

        public int StockQuantity { get; set; } = 0;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public virtual ICollection<BookSales> BookSales { get; set; } = new List<BookSales>();
    }
}
