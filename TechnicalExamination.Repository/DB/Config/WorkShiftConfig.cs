using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalExamination.Domain.WorkShifts;

namespace TechnicalExamination.Repository.DB.Config;

public class WorkShiftConfig : IEntityTypeConfiguration<WorkShift>
{
    public void Configure(EntityTypeBuilder<WorkShift> builder)
    {
        builder.HasOne(ws => ws.Station)
            .WithMany(s => s.WorkShifts)
            .HasForeignKey(ws => ws.StationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}