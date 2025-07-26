
using System.Globalization;

namespace CarRest.Entities
{
    internal class Invoice
    {
        public double BasicPayment { get; set; }
        public double Tax { get; set; }
        public double TotalPayment
        {
            get { return Tax +  BasicPayment; }
        }
        public Invoice(double basicPayment, double tax)
        {
            BasicPayment = basicPayment;
            Tax = tax;        
        }
        public override string ToString()
        {
            return $"""
                    INVOICE:
                    Basic payment: {BasicPayment.ToString("C2", new CultureInfo("en-us"))}
                    Tax: {Tax.ToString("C2", new CultureInfo("en-us"))}
                    Total payment: {TotalPayment.ToString("C2", new CultureInfo("en-us"))}
                    """;                
        }    
    }
}
