using CarRest.Entities;

namespace CarRest.Services
{
    internal class RentalService
    {
        public double PricePerHour { get; set; }
        public double PricePerDay { get; set; }

        public BrazilTaxService TaxService { get; set; }

       
        public RentalService(double pricePerHour, double pricePerDay, BrazilTaxService taxService)
        {
            PricePerHour = pricePerHour;
            PricePerDay = pricePerDay;
            TaxService = taxService;
            
        }
        public void ProcessInvoice(CarRental carRental)
        {
            TimeSpan duration = carRental.Finish.Subtract(carRental.Start);
            double basicPayment = 0.0;
            if(Math.Ceiling(duration.TotalHours) < 12.00)
            {
                basicPayment = Math.Ceiling(duration.TotalHours) * PricePerHour;
            }
            else
            {
                basicPayment = Math.Ceiling(duration.TotalDays) * PricePerDay;
            }

            carRental.Invoice = new Invoice(basicPayment, TaxService.Tax(basicPayment));

        }
    
    }
}
