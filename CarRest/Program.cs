using CarRest.Entities;
using CarRest.Services;
using System.Globalization;

namespace CarRest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter rental data");
            Console.Write("Model: ");
            string model = Console.ReadLine();
            Console.Write("Pickup (dd/mm/yyyy hh:mm): ");
            DateTime pickup = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy HH:mm",CultureInfo.InvariantCulture);
            Console.Write("Return (dd/mm/yyyy hh:mm): ");
            DateTime finish = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy HH:mm",CultureInfo.InvariantCulture);
            Console.Write("Enter price per hour: ");
            double pricePerHour = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Enter price per day: ");
            double pricePerDay = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);


            Vehicle vehicle = new Vehicle(model);
            CarRental carRental = new CarRental(pickup,finish,vehicle);
            RentalService rentalService = new RentalService(pricePerHour,pricePerDay,new BrazilTaxService());
            rentalService.ProcessInvoice(carRental);

            Console.WriteLine(carRental.Invoice);
        
        }
    }
}
