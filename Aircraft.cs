using System;
using System.Collections.Generic;
using System.Text;

namespace Final_project
{
    internal class Aircraft
    {
        public string TailNumber { get; }
        public string Model { get; private set; }
        public Engine AircraftEngine { get; private set; }

        public Aircraft(string tailNumber, string model)
            : this(tailNumber, model, "Jet-X", 5000)
        {
        }

        public Aircraft(string tailNumber, string model, string engineModel, int hp)
        {
            TailNumber = string.IsNullOrWhiteSpace(tailNumber) ? "SU-000" : tailNumber;
            Model = string.IsNullOrWhiteSpace(model) ? "Generic Jet" : model;
            AircraftEngine = new Engine(engineModel, hp);
        }

        public void ShowAircraftInfo()
        {
            Console.WriteLine($"Aircraft: {TailNumber} | Model: {Model} | Engine: {AircraftEngine.GetEngineInfo()}");
        }

    }
}
