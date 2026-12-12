namespace DefaultNamespace;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Aircraft Endpoints")]
public class AircraftsController(IAircraftQueryService aircraftQueryService) : ControllerBase
{
   [HttpGet]
    [SwaggerOperation(
        Summary = "Get all aircrafts",
        Description = "Retrieves the list of all aircrafts currently registered in the fleet.",
        OperationId = "GetAllAircrafts")]
    [SwaggerResponse(StatusCodes.Status200OK, "The list of aircrafts was successfully retrieved.", typeof(IEnumerable<AircraftResource>))]
    public async Task<IActionResult> GetAllAircrafts()
    {
        var getAllAircraftsQuery = new GetAllAircraftsQuery();
        var aircrafts = await aircraftQueryService.Handle(getAllAircraftsQuery);
        var aircraftResources = aircrafts.Select(AircraftResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(aircraftResources);
    }
}