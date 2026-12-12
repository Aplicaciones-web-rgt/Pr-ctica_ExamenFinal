namespace DefaultNamespace;

public interface IFlightRepository : IBaseRepository<Flight>
{
    Task<Flight?> FindByFlightNumberAsync(string flightNumber);
}