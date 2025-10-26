using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroubAssighments.Models.SalalahDeliveryExpress
{
    internal class Customer
    {
        public string Name { get; set; }
        public string ID { get; set; }
        public string Address { get; set; }

        public Customer(string name, string iD, string address)
        {
            this.Name = name;
            this.ID = iD;
            this.Address = address;
        }

       

    }
}
