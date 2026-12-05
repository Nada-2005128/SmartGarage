using System;
using System.Collections.Generic;
using System.Text;

namespace SmartGarage
{
    public class Car : Vehicle
    {
        public bool IsAutomatic { get; private set; }

        public Car(string plateNumber, string brand, string model, bool isAutomatic) : base(plateNumber, brand, model, VehicleType.Car)
        {
            IsAutomatic = isAutomatic;
        }
        public override decimal CalculateFee(int hours)
        {
            return hours * 20;
        }
        public override bool CanFitIn(ParkingSlot.SlotSize size)
        {
             if(size == ParkingSlot.SlotSize.Medium || size == ParkingSlot.SlotSize.Large)
                return true;
             return false;
        }
    }
}