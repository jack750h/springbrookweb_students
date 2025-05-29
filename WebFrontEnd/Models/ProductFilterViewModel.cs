using Model;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebFrontEnd.Models
{
    public class ProductFilterViewModel
    {
        public Product DisplayProduct { get; set; }
        public int IDQuery { get; set; }
        public string NameQuery { get; set; }
        public string SKUQuery { get; set; }
        public string ProdCodeQuery { get; set; }
        public decimal MinUnitPriceQuery { get; set; }
        public decimal MaxUnitPriceQuery { get; set; }

        [Display(Name = "Show Only Enabled?")]
        public bool ShowOnlyEnabled { get; set; }

        public List<Product> Products { get; set; }
    }
}