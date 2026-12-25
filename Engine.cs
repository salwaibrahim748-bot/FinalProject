using System;
using System.Collections.Generic;
using System.Text;

namespace Final_project
{
    internal class Engine
    {
        private string model;
        public int HorsePower { get; private set; }

        public Engine(string model, int horsePower)
        {
            this.model = string.IsNullOrWhiteSpace(model) ? "Standard-Engine" : model;
            HorsePower = horsePower > 0 ? horsePower : 1000;
        }

        public string GetEngineInfo()
        {
            return $"{model} ({HorsePower} HP)";
        }
    }
}
