using System;
using System.Collections.Generic;
using System.Text;

namespace Final_project
{
    internal class AirportSettings
    {
        public static string AirportName { get; private set; }
        public static double InternationalTaxRate { get; private set; }

        static AirportSettings()
        {
            string defaultName = "Cairo International Terminal";
            double defaultTax = 0.15;

            AirportName = string.IsNullOrWhiteSpace(defaultName) ? "Airport Terminal" : defaultName;
            InternationalTaxRate = (defaultTax >= 0 && defaultTax <= 0.50) ? defaultTax : 0.15;
        }
    }
}
