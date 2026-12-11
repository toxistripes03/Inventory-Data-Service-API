
namespace InventoryDataService.Models
{
    public class StockHistory
    {
        public int HistoryId { get; set; }

        public int ProductId { get; set; }

        public int OldQuantity { get; set; }

        public int NewQuantity { get; set; }

        public string Action { get; set; } = string.Empty;

        public DateTime UpdatedAt { get; set; }
    }
}