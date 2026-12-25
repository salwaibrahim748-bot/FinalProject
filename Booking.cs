using System;
using System.Collections.Generic;
using System.Text;

namespace Final_project
{
       public class Booking : IPayable, IPrintable
        {
            #region field
            private string bookingId = string.Empty;
            private string seatNumber = string.Empty;
            public Flight Flight { get; set; }
        #endregion

        #region prop
        public string BookingId
            {
                get { return bookingId; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value) || value.Length != 6 || value.Any(char.IsLower))
                    {
                        Console.WriteLine("Invalid booking ID. It must be 6 characters with no lowercase letters or spaces.");
                    }
                    else
                    {
                        bookingId = value;
                    }
                }
            }

            public string SeatNumber
            {
                get { return seatNumber; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        Console.WriteLine("Seat number cannot be empty.");
                    }
                    else
                    {
                        seatNumber = value;
                    }
                }
            }

            internal Passenger Passenger { get; set; }
            #endregion

            #region constructor
            internal Booking(string bookingId, string seatNumber, Passenger passenger , Flight flight)
            {
                BookingId = bookingId;
                SeatNumber = seatNumber;
                Passenger = passenger;
                Flight = flight;
        }
            #endregion

            #region Implement interfaces
            public double CalculatePayment()
            {
            if (Flight == null)
            {
                return 0;
            }

            return Flight.CalculateFare();
        }

            public void PrintDetails()
            {
            Console.WriteLine($"Airport : {AirportSettings.AirportName} Booking Details :  \n Booking ID : {BookingId} \n Seat Number: {SeatNumber}");
                if (Passenger != null)
                {
                    Passenger.Display_info();
                }
                else
                {
                    Console.WriteLine("Passenger  : Not assigned yet");
                }
                Console.WriteLine($"Payment    : {CalculatePayment()}");
            }
            #endregion
        }
    }

