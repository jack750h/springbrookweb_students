using Model;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebFrontEnd.Models
{
    public class CustomerFilterViewModel
    {
        public Customer DisplayCustomer { get; set; }
        public int IDQuery { get; set; }
        public string NameQuery { get; set; }
        public string PhoneQuery { get; set; }
        public string EmailQuery { get; set; }

        public List<Customer> Customers { get; set; }
    }
}
