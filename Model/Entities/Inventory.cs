using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Inventory
    {
        [Display(Name = "Product ID")]
        public int ProdID { get; set; }

        [Display(Name = "Product Name")]
        public string EnglishName { get; set; }

        [Display(Name = "Serial Number")]
        public string SerialNo { get; set; }

        [Display(Name = "Lot Number")]
        public string LotNo { get; set; }

        [Display(Name = "Date/Time")]
        public DateTime RecDateTime { get; set; }

        [Display(Name = "Quantity in Inventory")]
        public int QtyInInventory { get; set; }
    }
}
