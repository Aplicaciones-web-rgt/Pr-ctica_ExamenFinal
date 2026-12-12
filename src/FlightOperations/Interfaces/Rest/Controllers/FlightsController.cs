namespace DefaultNamespace;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Flight Endpoints")]
public class FlightsController(IFlightCommandService flightCommandService) : ControllerBase
{
    /// <summary>
    /// Registers and dispatches a new flight.
    /// </summary>
    /// <param name="resource">The flight registration payload.</param>
    /// <returns>The created <see cref="FlightResource"/> with HTTP 201 status.</returns>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create a new flight",
        Description = "Registers a new flight if the target aircraft is available and dispatches it.",
        OperationId = "CreateFlight")]
    [SwaggerResponse(StatusCodes.Status201Created, "The flight was successfully created.", typeof(FlightResource))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid request data or aircraft requires maintenance.")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "The specified aircraft was not found.")]
    public async Task<IActionResult> CreateFlight([FromBody] CreateFlightResource resource)
    {
        var createFlightCommand = CreateFlightCommandFromResourceAssembler.ToCommandFromResource(resource);
        var flight = await flightCommandService.Handle(createFlightCommand);
        if (flight is null) return BadRequest();

        var flightResource = FlightResourceFromEntityAssembler.ToResourceFromEntity(flight);
        return StatusCode(StatusCodes.Status201Created, flightResource);
    }
}