using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ProductAPI
    {
        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public int QuantityInInventory { get; set; }
    }

    public class Product
    {
        [Display(Name = "Product ID")]
        public int ProdID { get; set; }

        [Display(Name = "Product Name (English)")]
        public string EnglishName { get; set; }

        [Display(Name = "Product Name (French)")]
        public string FrenchName { get; set; }

        [Display(Name = "Product Code")]
        public string Code { get; set; }

        [Display(Name = "Sold Individually")]
        public bool SoldIndividually { get; set; }

        [Display(Name = "Unit Price")]
        public decimal UnitPrice { get; set; }

        [Display(Name = "HST")]
        public decimal HST { get; set; }

        [Display(Name = "Price per KG")]
        public decimal PricePerKg { get; set; }

        [Display(Name = "Price per Pound")]
        public decimal PricePerLbs { get; set; }

        [Display(Name = "Enabled?")]
        public bool Enabled { get; set; }

        [Display(Name = "Best Before Date (Days)")]
        public int BestBeforeDateDays { get; set; }

        [Display(Name = "SKU?")]
        public string SKU { get; set; }
    }
}
