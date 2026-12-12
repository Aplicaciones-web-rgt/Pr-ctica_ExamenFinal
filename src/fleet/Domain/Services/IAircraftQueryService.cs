namespace DefaultNamespace;

public interface IAircraftQueryService
{
    Task<IEnumerable<Aircraft>> Handle(GetAllAircraftQuery query);
}