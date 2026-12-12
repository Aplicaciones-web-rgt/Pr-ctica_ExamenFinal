namespace DefaultNamespace;

public static class CreateFlightCommandFromResourceAssembler
{
    public static CreateFlightCommand ToCommandFromResource(CreateFlightResource resource)
    {
        if (!Enum.TryParse<EFlightStatus>(resource.FlightStatus.Replace(" ", "_"), true, out var parsedStatus))
            throw new ArgumentException($"Invalid FlightStatus value: '{resource.FlightStatus}'.");

        if (!DateTime.TryParseExact(
                resource.DepartureTime,
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out var parsedDepartureTime))
        {
            throw new ArgumentException("DepartureTime must follow the format 'yyyy-MM-dd HH:mm:ss'.");
        }

        return new CreateFlightCommand(
            resource.AircraftId,
            resource.FlightNumber,
            resource.PassengerCount,
            parsedStatus,
            parsedDepartureTime);
    }
}