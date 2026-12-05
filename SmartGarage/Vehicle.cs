using System;
using System.Collections.Generic;
using System.Text;

namespace SmartGarage
{
    public abstract class Vehicle
    {
        public enum VehicleType
        {
            Motorcycle,
            Car,
            Truck
        }
        public string PlateNumber { get; private set; }
        public string Brand { get; private set; }
        public string Model { get; private set; }
        public VehicleType Type { get; private set; }


        protected Vehicle(string plateNumber, string brand, string model,VehicleType type)
        {
            if (string.IsNullOrWhiteSpace(plateNumber))
                throw new ArgumentException("Plate number is required!");

            PlateNumber = plateNumber.Trim().ToUpper();
            Brand = brand.Trim();
            Model = model.Trim();
            Type = type;
        }
        public abstract decimal CalculateFee(int hours);
        public abstract bool CanFitIn(ParkingSlot.SlotSize size);
    }
}
