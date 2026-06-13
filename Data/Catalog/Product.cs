using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using made_api.Classes;

namespace made_api.Data
{
    public static class ProductGroup {
        public const string POLI_KLINIK_DAN_ADM = "KLINIK";
        public const string OPERASI = "OPERASI";
        public const string LABORATORIUM = "LABORATORIUM";
        public const string APOTIK = "APOTIK";
        public const string RAWAT_INAP = "RAWAT_INAP";
        public const string PETSHOP = "PETSHOP";
        public const string GROOMING = "GROOMING";
        public const string PENITIPAN = "PENITIPAN";

        public static List<string> ValidGroups = new List<string>
        {
            POLI_KLINIK_DAN_ADM,
            OPERASI,
            LABORATORIUM,
            APOTIK,
            RAWAT_INAP,
            PETSHOP,
            GROOMING,
            PENITIPAN
        };

        public static void ThrowIfInvalid(string value) {
            if (!ValidGroups.Contains(value)) {
                throw new InvalidCastException($"{value} is not a valid ProductGroup");
            };
        }
        public static string GetGroupAtIndex(int index)
        {
            var count = ValidGroups.Count;
            if (index < 0 || index > count -1)
            {
                return null;
            };

            return ValidGroups[index];
        }
    }
    public class Product : UserTracker
    {
        public int Id { get; set; }
        [StringLength(25)]
        public string Sku { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; }
        public int UnitId { get; set; }
        public int? CategoryId { get; set; }

        public decimal PurchasingPrice { get; set; }
        public decimal NetPrice { get; set; }
        public decimal Markup { get; set; }
        public decimal MarkupPercent { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal ProductionCost { get; set; }

        public decimal SellingPrice { get; set; }

        public decimal Qty { get; set; }
        public bool TrackInventory { get; set; }
        public int MinimumQty { get; set; }

        // will be removed
        public bool PetShopProduct { get; set; }

        private string group;

        public string ProductGroup {
            get {
                return group;
            }
            set {
                //Data.ProductGroup.ThrowIfInvalid(value);
                group = value;
            }
        }

        public bool Discontinued { get; set; }

        public string Notes { get; set; }


        public virtual Unit Unit { get; set; }
        public virtual Category Category { get; set; }
        public virtual ICollection<ProductUnit> ProductUnits { get; set; }

        public Product()
        {
            ProductUnits = new HashSet<ProductUnit>();
        }

        public Product(Product model) : this()
        {
            Id = model.Id;
            Sku = model.Sku;
            Name = model.Name;
            UnitId = model.UnitId;
            PurchasingPrice = model.PurchasingPrice;
            NetPrice = model.NetPrice;
            Markup = model.Markup;
            MarkupPercent = model.MarkupPercent;
            Discount = model.Discount;
            DiscountPercent = model.DiscountPercent;
            ProductionCost = model.ProductionCost;
            SellingPrice = model.SellingPrice;
            Qty = model.Qty;
            TrackInventory = model.TrackInventory;
            MinimumQty = model.MinimumQty;
            Discontinued = model.Discontinued;
            Notes = model.Notes;
            CategoryId = model.CategoryId;
            PetShopProduct = model.PetShopProduct;
            ProductGroup = model.ProductGroup;

            if (model.ProductUnits != null)
            {
                foreach (var item in model.ProductUnits)
                {
                    ProductUnits.Add(
                        new ProductUnit(item)
                        );
                }
            }
        }
    }

}