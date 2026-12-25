using System;
using System.Collections.Generic;
using System.Text;

namespace Final_project
{
    public abstract class Flight
    {
        private string flightNumber;
        private string destination = string.Empty;
        private double baseprice;

        public string FlightNumber
        {
            get { return flightNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Invalid flight number!");
                }
                else 
                    flightNumber = value;
            }
        }
        public string Destination
        {
            get { return destination; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Invalid Destination!");
                }
                else 
                    destination = value;
            }
        }
        public double Baseprice
        {
            get { return baseprice; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Invalid base price!");
                }
                else
                    baseprice = value;
            }
        }
        protected Flight(string flightNumber, string destination, double baseprice)
        {
            FlightNumber = flightNumber;
            Destination = destination;
            Baseprice = baseprice;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Flight Number : {FlightNumber}");
            Console.WriteLine($"Destination : {Destination}");
            Console.WriteLine($"Base Price : {Baseprice}");
        }

        public abstract double CalculateFare();

    }


}
