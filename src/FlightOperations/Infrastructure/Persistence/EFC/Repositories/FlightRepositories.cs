namespace DefaultNamespace;

public class FlightRepository(AppDbContext context) : BaseRepository<Flight>(context), IFlightRepository
{
    /// <inheritdoc />
    public async Task<Flight?> FindByFlightNumberAsync(string flightNumber)
    {
        return await Context.Set<Flight>()
            .FirstOrDefaultAsync(f => f.FlightNumber == flightNumber);
    }
}