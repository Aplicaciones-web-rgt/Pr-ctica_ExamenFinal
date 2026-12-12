namespace DefaultNamespace;
using fleet.Domain.Mode.Aggregates;
using fleet.Domain.Repositories;

public class AircraftRepository(AppDbContext context) : BaseRepository<Aircraft>(context), IAircraftRepository
{
}