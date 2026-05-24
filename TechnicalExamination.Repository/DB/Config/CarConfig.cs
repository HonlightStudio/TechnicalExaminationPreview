using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalExamination.Domain.Cars;

namespace TechnicalExamination.Repository.DB.Config;

public class CarConfig : IEntityTypeConfiguration<Car>
{//TODO soft delete filter
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        
        
        builder.HasIndex(c => c.CarId).IsUnique();
        builder.Property(c => c.CarId).HasMaxLength(8);
        builder.HasOne(c => c.Owner)
            .WithMany(o => o.Cars)
            .HasForeignKey(c => c.OwnerId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}