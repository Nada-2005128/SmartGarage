using System;
using System.Collections.Generic;
using System.Text;

namespace SmartGarage
{
    public class Garage : IGarage
    {
        public string Name { get; private set; }
        private List<ParkingSlot> Slots;
        private List<Ticket> ParkingCars = new List<Ticket>();
        private List<Ticket> Tickets = new List<Ticket>();

        public Garage(string name, List<ParkingSlot> slots)
        {
            if (slots.Count == 0)
                throw new ArgumentException("Garage must have at least one parking slot!");

            Name = name.Trim();
            Slots = slots;
        }

        public int AvailableSlotsCount()
        {
            int count = 0;
            foreach (ParkingSlot slot in Slots)
            {
                if (slot.IsAvailable)
                    count++;
            }
            return count;
        }
        private ParkingSlot FindSlot(Vehicle vehicle)
        {
            foreach (ParkingSlot slot in Slots)
            {
                if (slot.IsAvailable && vehicle.CanFitIn(slot.Size))
                    return slot;
            }

            return null;
        }
        public Ticket Park(Vehicle vehicle)
        {
            if (vehicle == null)
                throw new ArgumentException("There's no Vehicle!");

            foreach (Ticket t in ParkingCars)
            {
                if (t.Vehicle.PlateNumber == vehicle.PlateNumber)
                    throw new InvalidOperationException("This vehicle is already parked!");
            }

            ParkingSlot slot = FindSlot(vehicle);
            if (slot == null)
                throw new InvalidOperationException("There's No suitable slot");

            slot.Reserve();

            Ticket ticket = new Ticket(vehicle, slot);
            ParkingCars.Add(ticket);
            Tickets.Add(ticket);

            return ticket;
        }
        public decimal Exit(string plateNumber)
        {
            if(string.IsNullOrWhiteSpace(plateNumber))
                throw new ArgumentException("Plate number is required!");

            plateNumber = plateNumber.Trim().ToUpper();

            Ticket ticket = null;

            foreach (Ticket t in ParkingCars)
            {
                if (t.Vehicle.PlateNumber == plateNumber)
                    ticket = t;
            }

            if (ticket == null)
                throw new InvalidOperationException("This vehicle is not in the garage!");

            decimal fee = ticket.FinalTicket();
            ticket.Slot.Release();
            ParkingCars.Remove(ticket);

            return fee;
        }
        public string Report()
        {
            decimal totalMoney= 0;
            int vehiclesCount = 0;

            foreach (Ticket t in Tickets)
            {
                totalMoney += t.Fee;
                vehiclesCount++;
            }

            return $"Total vehicles : {vehiclesCount}\n" + $"Total money: {totalMoney} EGP";
        }
    }
}