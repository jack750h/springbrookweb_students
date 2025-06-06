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

    public class Product : BaseEntity
    {
        [Display(Name = "Product ID")]
        public int ProdID { get; set; }

        [Display(Name = "Product Name (English)")]
        [Required(ErrorMessage = "Please enter the English Name.")]
        [StringLength(255, ErrorMessage = "The English Name cannot exceed 255 characters.")]
        public string EnglishName { get; set; }

        [Display(Name = "Product Name (French)")]
        public string FrenchName { get; set; } = string.Empty;

        [Display(Name = "Product Code")]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "Sold Individually")]
        public bool SoldIndividually { get; set; }

        [Display(Name = "Unit Price")]
        [Required(ErrorMessage = "Please enter the Unit Price.")]
        [Range(0.00, double.MaxValue, ErrorMessage = "Unit Price must be a positive number.")]
        [TwoDecimalPlaces(ErrorMessage = "Unit Price cannot have more than 2 decimal places.")]
        public decimal UnitPrice { get; set; }

        [Display(Name = "HST")]
        [Required(ErrorMessage = "Please enter the HST.")]
        [Range(0.00, double.MaxValue, ErrorMessage = "HST must be a positive number.")]
        [TwoDecimalPlaces(ErrorMessage = "HST cannot have more than 2 decimal places.")]
        public decimal HST { get; set; }

        [Display(Name = "Price per KG")]
        [Required(ErrorMessage = "Please enter the Price per KG.")]
        [Range(0.00, double.MaxValue, ErrorMessage = "Price per KG must be a positive number.")]
        [FourDecimalPlaces(ErrorMessage = "Price per KG cannot have more than 4 decimal places.")]
        public decimal PricePerKg { get; set; }

        [Display(Name = "Price per Pound")]
        [Required(ErrorMessage = "Please enter the Price per Round.")]
        [Range(0.00, double.MaxValue, ErrorMessage = "Price per Round must be a positive number.")]
        [FourDecimalPlaces(ErrorMessage = "Price per Round cannot have more than 4 decimal places.")]
        public decimal PricePerLbs { get; set; }

        [Display(Name = "Enabled?")]
        public bool Enabled { get; set; }

        [Display(Name = "Best Before Date (Days)")]
        [Required(ErrorMessage = "Please enter the Best Before Date.")]
        [Range(0, int.MaxValue, ErrorMessage = "Best Before Date (Days) must be a positive number.")]
        public int BestBeforeDateDays { get; set; }

        [Display(Name = "SKU")]
        public string SKU { get; set; }
    }
}
