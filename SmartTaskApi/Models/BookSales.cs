using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartTaskApi.Models
{
    [Table("BookSales")]
    public class BookSales
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SaleID { get; set; }

        [Required]
        public int BookID { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.Now;

        [Required]
        public int QuantitySold { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? TotalAmount { get; set; }

        [MaxLength(255)]
        public string? CustomerName { get; set; }

        [MaxLength(50)]
        public string? PaymentMethod { get; set; }

        [ForeignKey("BookID")]
        public virtual BookInventory? Book { get; set; }
    }
}
