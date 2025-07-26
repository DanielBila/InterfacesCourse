using CarRest.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRest.Services
{
    internal class RentalService
    {
        public double PricePerHour { get; set; }
        public double PricePerDay { get; set; }

        public BrasilTaxService TaxService { get; set; }

       
        public RentalService(double pricePerHour, double pricePerDay, BrasilTaxService taxService)
        {
            PricePerHour = pricePerHour;
            PricePerDay = pricePerDay;
            TaxService = taxService;
            
        }
        public void ProcessInvoice(CarRental carRental)
        {
            TimeSpan duration = carRental.Finish.Subtract(carRental.Finish);
            if(Math.Ceiling(duration.TotalHours) < 24.00)
            {

            }

        }
    
    }
}
