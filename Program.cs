using System;
using System.Collections.Generic;

namespace Final_project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Flights
            DomesticFlight domestic = new DomesticFlight("DM100", "Aswan", 1000, 100);
            InternationalFlight international = new InternationalFlight("IN200", "Paris", 5000, true);

            // People
            Passenger passenger = new Passenger("Sara Ahmed", "29901011234567", "P1", "female",
                "sara@mail.com", "01012345678", 25, "A1234567", "T001", 20);
            Pilot pilot = new Pilot("Omar Ali", "28505051234567", "E1", "male",
                "omar@mail.com", "01198765432", 40, 10000, "Flight Ops", 500, 50);

            // Bookings and boarding pass
            Booking booking1 = new Booking("AB1234", "12A", passenger, domestic);
            Booking booking2 = new Booking("CD5678", "14C", passenger, international);
            BoardingPass boardingPass = new BoardingPass("BP001", "Gate 5", booking2);

            // Airport (Aggregation)
            Airport airport = new Airport();
            airport.AddFlight(domestic);
            airport.AddFlight(international);
            airport.AddPerson(passenger);
            airport.AddPerson(pilot);

            Console.WriteLine("===== Airport =====");
            airport.ShowAllFlights();
            airport.ShowAllPeople();

            // Polymorphism 1: List<Flight>
            Console.WriteLine("===== Polymorphism: List<Flight> =====");
            List<Flight> flightList = new List<Flight>();
            flightList.Add(domestic);
            flightList.Add(international);
            foreach (Flight flight in flightList)
            {
                Console.WriteLine($"{flight.FlightNumber} fare : {flight.CalculateFare()}");
            }

            // Polymorphism 2: List<IPayable>
            Console.WriteLine("===== Polymorphism: List<IPayable> =====");
            List<IPayable> payables = new List<IPayable>();
            payables.Add(booking1);
            payables.Add(booking2);
            foreach (IPayable item in payables)
            {
                Console.WriteLine($"Payment : {item.CalculatePayment()}");
            }

            // Polymorphism 3: List<IPrintable>
            Console.WriteLine("===== Polymorphism: List<IPrintable> =====");
            List<IPrintable> printables = new List<IPrintable>();
            printables.Add(passenger);
            printables.Add(booking1);
            printables.Add(boardingPass);
            foreach (IPrintable item in printables)
            {
                item.PrintDetails();
                Console.WriteLine("--------------------");
            }
        }
    }
}
