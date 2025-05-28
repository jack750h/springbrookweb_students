using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Production
    {
        [Display(Name = "Device ID")]
        public int DeviceID { get; set; }

        [Display(Name = "Product ID")]
        public int ProdID { get; set; }

        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        [Display(Name = "Lot Number")]
        public string LotNo { get; set; }

        [Display(Name = "Serial Number")]
        public string SerialNo { get; set; }

        [Display(Name = "Gross Weight")]
        public decimal GrossWeight { get; set; }

        [Display(Name = "Tare Weight")]
        public decimal TareWeight { get; set; }

        [Display(Name = "Net Weight")]
        public decimal NetWeight { get; set; }

        [Display(Name = "Unit")]
        public string Unit { get; set; }

        [Display(Name = "Record Date/Time")]
        public DateTime RecDateTime { get; set; }

        [Display(Name = "Sold Date/Time")]
        public DateTime? SoldDateTime { get; set; }

        [Display(Name = "HST")]
        public decimal HST { get; set; }

        [Display(Name = "Unit Price")]
        public decimal UnitPrice { get; set; }

        [Display(Name = "Price")]
        public decimal Price { get; set; }

        [Display(Name = "Total Price")]
        public decimal TotalPrice { get; set; }

        [Display(Name = "Customer ID")]
        public int? CustomerID { get; set; }

        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; }

        [Display(Name = "Order Number")]
        public string OrderNo { get; set; }

        [Display(Name = "Order Collect Date/Time")]
        public DateTime? OrderCollectDateTime { get; set; }

        [Display(Name = "Inventory Flag")]
        public bool InventoryFlag { get; set; }

        [Display(Name = "Product Returned?")]
        public bool ProdReturn { get; set; }

        [Display(Name = "Delete Flag")]
        public bool DeleteFlag { get; set; }

        [Display(Name = "Device IP")]
        public string DeviceIP { get; set; }
    }
}
