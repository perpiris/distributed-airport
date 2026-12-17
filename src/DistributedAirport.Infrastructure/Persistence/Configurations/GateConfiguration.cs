using DistributedAirport.Domain.Gates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DistributedAirport.Infrastructure.Persistence.Configurations;

internal sealed class GateConfiguration : IEntityTypeConfiguration<Gate>
{
    public void Configure(EntityTypeBuilder<Gate> builder)
    {
        builder.ToTable("Gates");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .ValueGeneratedNever();

        // An owned type, not a complex property: EF Core does not support an index on the
        // columns of a complex property, and the gate code must be unique.
        builder.OwnsOne(e => e.Code, code =>
        {
            code.Property(m => m.Concourse)
                .HasColumnName("Concourse")
                .HasMaxLength(1)
                .IsFixedLength();

            code.Property(m => m.Number)
                .HasColumnName("Number");

            code.HasIndex(m => new { m.Concourse, m.Number })
                .IsUnique();
        });
        builder.Navigation(e => e.Code)
            .IsRequired();

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
    }
}
