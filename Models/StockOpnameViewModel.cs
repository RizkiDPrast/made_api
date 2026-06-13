using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace made_api.Models
{
    public class StockOpnameViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int UnitId { get; set; }

        public bool PetshopProduct { get; set; }
        public string CategoryName { get; set; }
        public string ProductName { get; set; }
        public string UnitName { get; set; }
        public int Qty { get; set; }
        public int MinimumQty { get; set; }

        public decimal PurchasingPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public DateTime? ExpDate { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public string LastNote { get; set; }
    }
}
