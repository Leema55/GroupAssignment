using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroubAssighments.Models.SalalahDeliveryExpress
{
    internal class Driver
    {
        public string Name { get; set; }
        public string ID { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(string name, string iD, string phoneNumber)
        {
            Name = name;
            ID = iD;
            PhoneNumber = phoneNumber;
        }



    }
}
