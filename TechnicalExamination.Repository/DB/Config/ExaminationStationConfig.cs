using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalExamination.Domain.ExaminationStations;

namespace TechnicalExamination.Repository.DB.Config;

public class ExaminationStationConfig : IEntityTypeConfiguration<ExaminationStation>
{
    public void Configure(EntityTypeBuilder<ExaminationStation> builder)
    {
       builder.Property(e => e.Name)
           .HasMaxLength(100);

       builder.HasOne(e => e.City)
           .WithMany(c => c.Stations)
           .HasForeignKey(e => e.CityId)
           .OnDelete(DeleteBehavior.NoAction);

    }
}