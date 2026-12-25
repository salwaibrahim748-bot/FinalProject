using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Final_project
{
    internal class Person
    {
        protected string full_name = string.Empty;

        public string Full_Name
        {
            get { return full_name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) ||value.All(char.IsDigit))
                {
                    Console.WriteLine("Invalid Name");
                    
                }
                else
                full_name = value;
            }
        }

        private string national_Id = string.Empty;

        public string National_Id
        {
            get { return national_Id; }
            set
            { 
                if(value==null||value.Length!=14||!value.All(char.IsDigit))
                {
                    Console.WriteLine("ivalid national ID");
                }
                else
                national_Id = value;
            }
        }
        private string id = string.Empty;

        public string Id
        {
            get { return id; }
            set
            { 
                if( string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("ID can not be empty");
                }
                else
                id = value; 
            }
        }

        private string gender = string.Empty;

        public string Gender
        {
            get { return gender; }
            set { 
                if(string.IsNullOrWhiteSpace(value) ||( value!="male"&& value!="female"))
                {
                    Console.WriteLine("Invalid Gender");
                }
                else
                gender = value; 
            }
        }
        private string email = string.Empty;

        public string Email
        {
            get { return email; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value)||!value.Contains("@")||!value.Contains("."))
                {
                    Console.WriteLine("Invalid Email");
                }
                else
                email = value;
            }
        }


        private string phone_num = string.Empty;

        public string Phone_num
        {
            get { return phone_num; }
            set 
            {
               if(string.IsNullOrWhiteSpace(value) || value.Length != 11 ||!value.All(char.IsDigit) ||!value.StartsWith("01"))
               {
                    Console.WriteLine("Invalid phone number");
                    
               }
               else
               {
                    phone_num = value;
               }
            }
        }


        private int age;

        public int Age
        {
            get { return age; }
            set
            {
                if(value<=0||value>120)
                {
                    Console.WriteLine("Invalid age");
                }
                else
                age = value;
            }
        }

        public Person(string full_name,string national_Id,string id,string gender,string email,string phone_num, int age)
        {
            Full_Name = full_name;
            National_Id = national_Id;
            Id = id;
            Gender = gender;
            Email = email;
            Phone_num = phone_num;
            Age = age;
        }
        public virtual void Display_info()
        {
            Console.WriteLine($"Name : {Full_Name}\nNational ID : {National_Id}\nID : {Id}\nGender : {Gender}\nEmail : {Email}\nPhone_num : {Phone_num}\nAge :{Age}");
        }


    }
}
