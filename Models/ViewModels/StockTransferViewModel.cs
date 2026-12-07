
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MiniMarket.ViewModels
{
    public class StockTransferViewModel
    {
        [Required(ErrorMessage = "Please select the source location.")]
        public int? FromLocationId { get; set; }

        [Required(ErrorMessage = "Please select the destination location.")]
        public int? ToLocationId { get; set; }

        [Required(ErrorMessage = "Please select a user.")]
        public int? UserId { get; set; }

        public List<StockTransferItemViewModel> Items { get; set; }
            = new List<StockTransferItemViewModel>
            {
                new StockTransferItemViewModel()
            };
    }
}
