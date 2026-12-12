namespace DefaultNamespace;

public class AircraftConfiguration : IEntityTypeConfiguration<Aircraft>
{
    public void Configure(EntityTypeBuilder<Aircraft> builder)
    {
        builder.ToTable("aircrafts");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Property(a => a.TailNumber).IsRequired().HasMaxLength(20);
        builder.Property(a => a.Model).IsRequired().HasMaxLength(100);
        builder.Property(a => a.ActiveFlightId).IsRequired(false);

        // Regla 1: OperationalStatus es calculado, no debe persistirse en BD
        builder.Ignore(a => a.OperationalStatus);

        // Mapeo del Value Object Period
        builder.OwnsOne(a => a.MaintenancePeriod, period =>
        {
            period.WithOwner().HasForeignKey("Id");
            period.Property(p => p.StartDate).HasColumnName("start_date").IsRequired();
            period.Property(p => p.EndDate).HasColumnName("end_date").IsRequired();
        });
    }
}