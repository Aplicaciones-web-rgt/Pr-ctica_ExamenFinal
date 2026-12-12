namespace DefaultNamespace;

public class FlightCommandService
{
    public interface IFlightCommandService
    {
        Task<Flight?> Handle(CreateFlightCommand command);
    }
}