using CapstoneProject.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Customer : BaseEntity
    {
        [Display(Name = "Customer ID")]
        public int CustID { get; set; }

        [Display(Name = "Customer Name")]
        [Required(ErrorMessage = "Please enter the Customer Name.")]
        [StringLength(255, ErrorMessage = "The Customer Name cannot exceed 255 characters.")] 
        public string CustName { get; set; }

        [Display(Name = "Customer Phone")]
        [RegularExpression(@"^\(\d{3}\) \d{3}-\d{4}$", ErrorMessage = "Enter a valid phone number in format (123) 456-7890.")]
        public string CustPhone { get; set; }

        [Display(Name = "Customer Email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string CustEmail { get; set; }

        [Display(Name = "Customer Address")]
        public string CustAddress { get; set; }
        [Display(Name = "Customer Notes")]
        public string CustNote { get; set; }
    }
}
