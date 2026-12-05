using System;
using System.Collections.Generic;
using System.Text;

namespace SmartGarage
{
    public class Truck : Vehicle
    {
        public bool IsRefrigerated { get; private set; }

        public Truck(string plateNumber, string brand, string model, bool isRefrigerated) : base(plateNumber, brand, model, VehicleType.Truck)
        {
            IsRefrigerated = isRefrigerated;
        }
        public override decimal CalculateFee(int hours)
        {
            return hours * 40;
        }
        public override bool CanFitIn(ParkingSlot.SlotSize size)
        {
            if (size == ParkingSlot.SlotSize.Large)
                return true;
            return false;
        }
    }
}