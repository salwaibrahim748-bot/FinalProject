using System;
using System.Collections.Generic;
using System.Text;

namespace Final_project
{
    internal class DomesticFlight :Flight
    {
        private double serviceFee;
        public double ServiceFee
        {
            get { return serviceFee; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Invalid service fee!");
                }
                else
                    serviceFee = value;
            }
        }
        public DomesticFlight(string flightNumber,string destination , double baseprice ,double serviceFee ):base (flightNumber,destination ,baseprice)
        {
            ServiceFee = serviceFee;
        }

        public override double CalculateFare()
        {
            return Baseprice + ServiceFee;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Service Fee : {ServiceFee}");
            Console.WriteLine($"Total Domestic Fare : {CalculateFare()}");

        }

    }
}
