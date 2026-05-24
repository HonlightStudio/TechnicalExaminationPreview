using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalExamination.Domain.Turns;

namespace TechnicalExamination.Repository.DB.Config;

public class TurnConfig : IEntityTypeConfiguration<Turn>
{
    public void Configure(EntityTypeBuilder<Turn> builder)
    {
        builder.HasOne(t => t.User)
            .WithMany(u => u.Turns)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.NoAction);
        
        builder.HasOne(t => t.Car)
            .WithMany(c=> c.Turns)
            .HasForeignKey(t => t.CarId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}