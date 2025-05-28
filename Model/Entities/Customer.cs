using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Customer
    {
        [Display(Name = "Customer ID")]
        public int CustID { get; set; }

        [Display(Name = "Customer Name")]
        public string CustName { get; set; }

        [Display(Name = "Customer Phone")]
        public string CustPhone { get; set; }

        [Display(Name = "Customer Email")]
        public string CustEmail { get; set; }

        [Display(Name = "Customer Address")]
        public string CustAddress { get; set; }

        [Display(Name = "Customer Notes")]
        public string CustNote { get; set; }
    }
}
