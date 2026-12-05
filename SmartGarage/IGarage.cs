using SmartGarage;

public interface IGarage
{
    string Name { get; }
    Ticket Park(Vehicle vehicle);
    decimal Exit(string plateNumber);
    int AvailableSlotsCount();
    string Report();
}