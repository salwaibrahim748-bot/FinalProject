using System;
using System.Collections.Generic;
using System.Text;

namespace Final_project
{
    internal class Passenger : Person , IPrintable
    {
		private string passport_num = string.Empty;

        public string Passport_num
		{
			get { return passport_num; }
			private set 
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					Console.WriteLine("Invalid passport num");
				}
				else
				passport_num = value;
			}
		}

		private string ticket_num = string.Empty;

        public string Ticket_num
		{
			get { return ticket_num; }
			set
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					Console.WriteLine("Invalid ticket num");
				}
				else
				{
					ticket_num = value;
				}
			}
		}

		private double baggage_weight;

		public double Baggage_weight
        {
			get { return baggage_weight; }
			set
			{ 
				if(value<0)
				{
					Console.WriteLine("Invalid Baggage weight");
				}
				else
				baggage_weight = value;
			}
		}
		public Passenger(string full_name,string national_Id, string id, string gender, string email,
			string phone_num, int age, string passport_num, string ticket_num, double baggage_weight):base(full_name, national_Id, id, gender, email,phone_num,age)
		{
			Passport_num = passport_num;
			Ticket_num= ticket_num;
			Baggage_weight= baggage_weight;
		}
        public override void Display_info()
        {
            base.Display_info();
			Console.WriteLine($"Passport num is : {passport_num}\nTicket num is : {ticket_num}\nBaggage weight : {baggage_weight}");
        }

        public void PrintDetails()
        {
            Display_info();
        }
    }
}
