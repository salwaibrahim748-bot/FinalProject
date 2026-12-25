using System;
using System.Collections.Generic;
using System.Text;

namespace Final_project
{
    internal sealed class BoardingPass : IPrintable
    {
        private string boardingPassId = string.Empty;
        private string gate = string.Empty;

        public Booking Booking { get; private set; }

        public string BoardingPassId
        {
            get { return boardingPassId; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Invalid boarding pass ID!");
                }
                else
                    boardingPassId = value;
            }
        }

        public string Gate
        {
            get { return gate; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Invalid gate!");
                }
                else
                    gate = value;
            }
        }

        public BoardingPass(string boardingPassId, string gate, Booking booking)
        {
            BoardingPassId = boardingPassId;
            Gate = gate;
            Booking = booking;
        }

        public void PrintDetails()
        {
            Console.WriteLine($"Boarding Pass ID : {BoardingPassId}");
            Console.WriteLine($"Gate : {Gate}");
            if (Booking != null)
            {
                Console.WriteLine($"Seat Number : {Booking.SeatNumber}");
                if (Booking.Flight != null)
                {
                    Console.WriteLine($"Flight Number : {Booking.Flight.FlightNumber}");
                    Console.WriteLine($"Destination : {Booking.Flight.Destination}");
                }
            }
            else
            {
                Console.WriteLine("Booking : Not assigned yet");
            }
        }
    }
}
