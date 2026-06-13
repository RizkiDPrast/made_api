

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace made_api.Data
{
    public class ProductUnit
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int UnitId { get; set; }
        [Required]
        public string UnitName { get; set; }
        public int BaseUnitId { get; set; }
        public decimal ToBaseMultiplier { get; set; }
        public decimal UnitPrice { get; set; }

        [JsonIgnore]
        public virtual Product Product { get; set; }
        public virtual Unit Unit { get; set; }
        public virtual Unit BaseUnit { get; set; }

        public ProductUnit()
        {

        }
        public ProductUnit(ProductUnit model)
        {
            Id = model.Id;
            ProductId = model.ProductId;
            UnitId = model.UnitId;
            UnitName = model.UnitName;
            BaseUnitId = model.BaseUnitId;
            ToBaseMultiplier = model.ToBaseMultiplier;
            UnitPrice = model.UnitPrice;
        }
    }
}