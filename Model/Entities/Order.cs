using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entities
{
    public class Order : BaseEntity
    {
        public string OrderNo { get; set; }
        public int CustomerID { get; set; }
        public int ProductCount { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}
