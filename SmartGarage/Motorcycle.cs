using System;
using System.Collections.Generic;
using System.Text;

namespace SmartGarage
{
    public class Motorcycle : Vehicle
    {
        public bool IsElectric { get; private set; }

        public Motorcycle(string plateNumber, string brand, string model, bool isElectric) : base(plateNumber, brand, model, VehicleType.Motorcycle)
        {
            IsElectric = isElectric;
        }
        public override decimal CalculateFee(int hours)
        {
            return hours * 10;
        }
        public override bool CanFitIn(ParkingSlot.SlotSize size)
        {
            return true;
        }
    }
}