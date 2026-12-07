
using System.ComponentModel.DataAnnotations;

namespace MiniMarket.ViewModels
{
    public class StockTransferItemViewModel
    {
        [Required(ErrorMessage = "Please select a product batch.")]
        public int? BatchId { get; set; }

        [Required(ErrorMessage = "Please enter the transfer quantity.")]
        [Range(0.01, double.MaxValue,
            ErrorMessage = "Quantity must be greater than zero.")]
        public decimal Quantity { get; set; }
    }
}
