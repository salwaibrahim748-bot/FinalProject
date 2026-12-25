using System;
using System.Collections.Generic;
using System.Text;
using Final_project;

namespace Final_project
{
    internal class Pilot : Employee
    {
        private int flightHours;
        private double hourlyRate;

        public int FlightHours
        {
            get { return flightHours; }
            set
            {
                if(value < 0)
                {
                    Console.WriteLine("Invalid flight hours!");
                }
                else
                    flightHours=value;
            }
        }
        public double HourlyRate
        {
            get { return hourlyRate; }
            set
            {
                if( value < 0)
                {
                    Console.WriteLine("Invalid hourly rate!");
                }
                else 
                    hourlyRate=value;
            }
        }
        public Pilot(string full_name , string national_id,string id ,string gender ,string email,string phone_num,int age , int base_salary,string department,int flightHours,double hourlyRate)
            : base(full_name,national_id,id,gender,email,phone_num,age,base_salary,department)
        {
            FlightHours = flightHours;
            HourlyRate = hourlyRate;
        }
        public override double CalculatePayment()
        {
            return base_salary + (FlightHours * HourlyRate);
        }
        public override void Display_info()
        {
            base.Display_info();
            Console.WriteLine($"Flight Hours : {FlightHours}");
            Console.WriteLine($"Hourly Rate : {HourlyRate}");
            Console.WriteLine($"Total Pilot Payment : {CalculatePayment()}");
        }

    }
}
