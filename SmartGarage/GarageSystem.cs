using System;
using System.Collections.Generic;
using System.Text;

namespace SmartGarage
{
    public class GarageSystem
    {
        private List<IGarage> Garages = new List<IGarage>();

        public void AddGarage(IGarage garage)
        {
            if (garage == null)
                throw new ArgumentException("Garage is required!");

            foreach (IGarage g in Garages)
            {
                if (g.Name.ToUpper() == garage.Name.ToUpper())
                    throw new InvalidOperationException("A garage with this name already exists!");
            }

            Garages.Add(garage);
        }

        public IGarage GetGarage(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Garage name is required!");

            foreach (IGarage g in Garages)
            {
                if (g.Name.ToUpper() == name.Trim().ToUpper())
                    return g;
            }

            throw new InvalidOperationException("Garage not found!");
        }
        public string AllReports()
        {
            string result = "";

            foreach (IGarage g in Garages)
            {
                result += $"--- {g.Name} ---\n";
                result += g.Report() + "\n";
            }

            return result;
        }
    }
}