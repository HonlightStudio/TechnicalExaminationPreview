using Microsoft.EntityFrameworkCore;
using TechnicalExamination.Domain.Cars;
using TechnicalExamination.Domain.Cities;
using TechnicalExamination.Domain.ExaminationReports;
using TechnicalExamination.Domain.ExaminationStations;
using TechnicalExamination.Domain.States;
using TechnicalExamination.Domain.Turns;
using TechnicalExamination.Domain.Users;
using TechnicalExamination.Domain.WorkShifts;

namespace TechnicalExamination.Repository.DB;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Car> Cars { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<ExaminationReport> ExaminationReports { get; set; }
    public DbSet<ExaminationStation> ExaminationStations { get; set; }
    public DbSet<State> States { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<WorkShift> WorkShifts { get; set; }
    public DbSet<Turn> Turns { get; set; }




    //"Data Source=.; Initial Catalog=CarExamination; Integrated Security=True; Connect Timeout=30; Encrypt=True; TrustServerCertificate=True;"
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}