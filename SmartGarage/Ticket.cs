using System;
using System.Collections.Generic;
using System.Text;

namespace SmartGarage
{
    public class Ticket
    {
        public Vehicle Vehicle { get; private set; }
        public ParkingSlot Slot { get; private set; }
        public DateTime EntryTime { get; private set; }
        public DateTime? ExitTime { get; private set; } = null;
        public decimal Fee { get; private set; }

        public Ticket(Vehicle vehicle, ParkingSlot slot)
        {
            Vehicle = vehicle;
            Slot = slot;
            EntryTime = DateTime.Now;
        }

        public decimal FinalTicket()
        {
            if (ExitTime != null)
                throw new InvalidOperationException("This ticket is already done!");

            ExitTime = DateTime.Now;

            TimeSpan duration = ExitTime.Value - EntryTime;
            int hours = (int)Math.Ceiling(duration.TotalHours);

            Fee = Vehicle.CalculateFee(hours);

            if (hours > 24)
                Fee += (hours - 24) * 10;

            return Fee;
        }
    }
}