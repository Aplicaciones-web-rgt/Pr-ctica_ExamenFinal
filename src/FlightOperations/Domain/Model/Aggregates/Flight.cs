namespace DefaultNamespace;

public partial class Flight : IEntityWithCreatedUpdatedDate
{
    public int Id { get; private set; }
    public int AircraftId { get; private set; }
    public string FlightNumber { get; private set; } = string.Empty;
    public int PassengerCount { get; private set; }
    public EFlightStatus FlightStatus { get; private set; }
    public DateTime DepartureTime { get; private set; }

    public DateTimeOffset? CreatedDate { get; set; }
    public DateTimeOffset? UpdatedDate { get; set; }

    protected Flight() { }

    public Flight(int aircraftId, string flightNumber, int passengerCount, EFlightStatus flightStatus, DateTime departureTime)
    {
        if (aircraftId <= 0)
            throw new ArgumentException("AircraftId must be greater than zero.");
        if (string.IsNullOrWhiteSpace(flightNumber))
            throw new ArgumentException("FlightNumber cannot be empty.");
        if (passengerCount <= 0)
            throw new ArgumentException("PassengerCount must be greater than zero.");
        if (departureTime > DateTime.UtcNow)
            throw new ArgumentException("DepartureTime cannot be in the future.");

        AircraftId = aircraftId;
        FlightNumber = flightNumber;
        PassengerCount = passengerCount;
        FlightStatus = flightStatus;
        DepartureTime = departureTime;
    }

    public Flight(CreateFlightCommand command)
        : this(command.AircraftId, command.FlightNumber, command.PassengerCount, command.FlightStatus, command.DepartureTime)
    {
    }
}