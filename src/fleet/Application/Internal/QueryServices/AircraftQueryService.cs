using fleet.Domain.Model.Aggregates;
using fleet.Domain.Model.Queries;
using fleet.Domain.Repositories;
using fleet.Domain.Services;

namespace AmericanAirlines.FleetManagement.u202310000.Fleet.Application.Internal.QueryServices;

public class AircraftQueryService(IAircraftRepository aircraftRepository) : IAircraftQueryService
{
       public async Task<IEnumerable<Aircraft>> Handle(GetAllAircraftsQuery query)
    {
        return await aircraftRepository.ListAsync();
    }
}