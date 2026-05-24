using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalExamination.Domain.ExaminationReports;

namespace TechnicalExamination.Repository.DB.Config;

public class ExaminationReportConfig : IEntityTypeConfiguration<ExaminationReport>
{
    public void Configure(EntityTypeBuilder<ExaminationReport> builder)
    {
        builder.HasOne(e => e.Station)
            .WithMany(e => e.Reports)
            .HasForeignKey(e => e.StationId)
            .OnDelete(DeleteBehavior.NoAction);
        
        builder.HasOne(e => e.Car)
            .WithMany(c => c.Reports)
            .HasForeignKey(e => e.CarId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}