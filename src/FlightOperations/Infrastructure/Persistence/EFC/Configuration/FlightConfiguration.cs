namespace DefaultNamespace;

public class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    /// <summary>
    /// Configures the database mapping rules for the Flight entity.
    /// </summary>
    /// <param name="builder">The entity type builder for Flight.</param>
    public void Configure(EntityTypeBuilder<Flight> builder)
    {
        builder.ToTable("flights");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Property(f => f.AircraftId).IsRequired();
        builder.Property(f => f.FlightNumber).IsRequired().HasMaxLength(20);
        builder.Property(f => f.PassengerCount).IsRequired();
        builder.Property(f => f.FlightStatus).HasConversion<string>().IsRequired().HasMaxLength(20);
        builder.Property(f => f.DepartureTime).IsRequired();
    }
}