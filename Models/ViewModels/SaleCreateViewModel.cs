
using System.ComponentModel.DataAnnotations;

namespace MiniMarket.ViewModels
{
    public class SaleCreateViewModel
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public int LocationId { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal Quantity { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal UnitPrice { get; set; }

        public string? PaymentMethod { get; set; }

        public string? PaymentStatus { get; set; }

        public string? SaleStatus { get; set; }
    }
}
