using System;
using System.Collections.Generic;
using System.Text;

namespace Final_project
{
    internal class Airport
    {
        private List<Flight> flights;
        private List<Person> people;

        public string Name
        {
            get { return AirportSettings.AirportName; }
        }

        public Airport()
        {
            flights = new List<Flight>();
            people = new List<Person>();
        }

        public void AddFlight(Flight flight)
        {
            if (flight == null)
            {
                Console.WriteLine("Cannot add an empty flight!");
            }
            else
            {
                flights.Add(flight);
            }
        }

        public void AddPerson(Person person)
        {
            if (person == null)
            {
                Console.WriteLine("Cannot add an empty person!");
            }
            else
            {
                people.Add(person);
            }
        }

        public void ShowAllFlights()
        {
            Console.WriteLine($"Flights at {Name} ({flights.Count}) :");
            foreach (Flight flight in flights)
            {
                flight.DisplayInfo();
                Console.WriteLine("--------------------");
            }
        }

        public void ShowAllPeople()
        {
            Console.WriteLine($"People at {Name} ({people.Count}) :");
            foreach (Person person in people)
            {
                person.Display_info();
                Console.WriteLine("--------------------");
            }
        }
    }
}
