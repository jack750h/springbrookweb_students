using Model;
using Model.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebFrontEnd.Models
{
    public class CustomerWithOrdersVM
    {
        public Customer Customer { get; set; }
        public List<Order> Orders { get; set; }
    }
}