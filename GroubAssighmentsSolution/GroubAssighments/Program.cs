using GroubAssighments.Models.SalalahDeliveryExpress;

namespace GroubAssighments
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Customer> customers = new List<Customer>();
            List<Driver> drivers = new List<Driver>();
            List<Delivery> deliveries = new List<Delivery>();

            customers.Add(new Customer("Leema" , "9999" , "Salalah"));
            customers.Add(new Customer("Salim" , "S666" , "Taqah"));
            customers.Add(new Customer("Hanadi" , "H777", "Saadah"));

            drivers.Add(new Driver("Said" , "9900" , "90909898"));
            drivers.Add(new Driver("Mohammed", "9901", "91755255"));
            drivers.Add(new Driver("Ahmed", "9902", "98122888"));




            Delivery d1 = new Delivery(77990, customers[0], drivers[0]);
            d1.AssignDriver()




}
    }
}
