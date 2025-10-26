using GroubAssighments.Models.SalalahDeliveryExpress.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroubAssighments.Models.SalalahDeliveryExpress
{
    internal class Delivery
    {
        public int Id { get; set; }
        public Customer Customer { get; set; }
        public Driver Driver { get; set; }  
        public DeliveryStatus Status { get; set; }

        public Delivery(int id, Customer customer, Driver driver, DeliveryStatus status)
        {
            Id = id;
            Customer = customer;
            Driver = driver;
            Status = status;
        }


        public void AssignDriver(Driver driver) 
        {
            Driver = driver; // اول ما يتم تعيين السايق على طول بنغير الحالة الى ان الطلبية في الطريق
            Status = DeliveryStatus.OnTheWay;// هنا عينت حالة الطلب 
        }


        
        public void AssignStatus(DeliveryStatus status)
        {
            Status = DeliveryStatus.Delivery;
        }

        
    }
}
