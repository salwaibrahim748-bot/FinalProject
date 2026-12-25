using Final_project;
using System;
using System.Collections.Generic;
using System.Text;

namespace Final_project
{
    public class InternationalFlight : Flight
    {
        public bool RequiresVisa {  get; private set; }
        public InternationalFlight (string flightNumber, string destination, double baseprice , bool requiresVisa) :base(flightNumber, destination, baseprice)
        {
            RequiresVisa = requiresVisa;
        }
        public override double CalculateFare()
        {
            double tax = Baseprice * AirportSettings.InternationalTaxRate;
            return Baseprice + tax;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Requires Visa : {RequiresVisa}");
            Console.WriteLine($"Total Fare (with tax) : {CalculateFare()}");
        }
    }
}
