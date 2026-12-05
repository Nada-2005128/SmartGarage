namespace SmartGarage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<ParkingSlot> slots = new List<ParkingSlot>
            {
                new ParkingSlot(1, ParkingSlot.SlotSize.Small),
                new ParkingSlot(2, ParkingSlot.SlotSize.Medium),
                new ParkingSlot(3, ParkingSlot.SlotSize.Large),
                new ParkingSlot(4, ParkingSlot.SlotSize.Small),
                new ParkingSlot(5, ParkingSlot.SlotSize.Medium),
                new ParkingSlot(6, ParkingSlot.SlotSize.Large)
            };

            Garage garage = new Garage("Mansoura", slots);

            Console.WriteLine("=== Normal cases ===");

            Ticket carTicket1 = garage.Park(new Car("CAR 111", "Toyota", "Corolla", true));
            Console.WriteLine($"Car parked in slot {carTicket1.Slot.Id}");

            Ticket truckTicket1 = garage.Park(new Truck("TRK 222", "Volvo", "FH16", true));
            Console.WriteLine($"Truck parked in slot {truckTicket1.Slot.Id}");

            Ticket motoTicket1 = garage.Park(new Motorcycle("MOT 333", "Honda", "CB500", false));
            Console.WriteLine($"Motorcycle parked in slot {motoTicket1.Slot.Id}");

            Ticket carTicket2 = garage.Park(new Car("CAR 222", "Toyota", "Corolla", true));
            Console.WriteLine($"Car parked in slot {carTicket2.Slot.Id}");

        }
    }
}