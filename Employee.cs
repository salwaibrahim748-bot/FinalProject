using System;
using System.Collections.Generic;
using System.Text;

namespace Final_project
{
    internal class Employee:Person
    {
		protected double base_salary;

		public double Base_salary
		{
			get { return base_salary; }
			set 
			{
				if(value<0)
				{
					Console.WriteLine("Invalid base salary");
				}
				else
				base_salary = value; 
			}
		}

		private string department = string.Empty;

		public string Department
		{
			get { return department; }
			set 
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					Console.WriteLine("Invalid department");
				}
				else
				department = value; 
			}
		}
		public Employee(string full_name, string national_Id, string id, string gender, 
			string email, string phone_num, int age, int base_salary, string department) :base(full_name, national_Id, id, gender, email, phone_num, age)
		{
			Base_salary = base_salary;
			Department = department;
		}
        public override void Display_info()
        {
            base.Display_info();
            Console.WriteLine($"Base salary is : {base_salary}\ndepartment is : {department}");
        }
        public virtual double CalculatePayment()
        {
            return base_salary;
        }

    }
}
