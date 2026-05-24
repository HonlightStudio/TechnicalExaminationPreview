using Microsoft.EntityFrameworkCore;
using TechnicalExamination.Domain.Cars;
using TechnicalExamination.Repository.DB;

namespace TechnicalExamination.Repository.Repositories;

public class CarRepository(AppDbContext dbContext) : GenericRepository<Car>(dbContext), ICarRepository
{
    public async Task ChangeOwnerAsync(int carId, int newOwnerId)
    {
        var car = await DbContext.Cars.FirstOrDefaultAsync(c => c.Id == carId);
        if (car is null)
            throw new ArgumentException($"Car {carId} does not exist");
        var user = await DbContext.Users.FirstOrDefaultAsync(u => u.Id == newOwnerId);
        if (user is null)
            throw new ArgumentException($"User {newOwnerId} does not exist");
        car.OwnerId = newOwnerId;
        DbContext.Cars.Update(car);
        await DbContext.SaveChangesAsync();
    }

    public async Task<Car?> GetCarByCarIdAsync(string carId)
    {
        var car = await DbContext.Cars.Include(c => c.Owner).FirstOrDefaultAsync(c => c.CarId == carId);
        return car;
    }

    public override async Task<List<Car>> GetAllAsync(int page, int pageSize)
    {
        var cars = DbContext.Cars.Include(c => c.Owner).OrderBy(c => c.CarId).Skip((page - 1) * pageSize)
            .Take(pageSize);
        return await cars.ToListAsync();
    }

    public override async Task<Car?> GetByIdAsync(int id)
    {
        var car = await DbContext.Cars.Include(c => c.Owner).FirstOrDefaultAsync(c => c.Id == id);
        return car;
    }

    public async Task<List<Car>> GetCarsByOwnerIdAsync(int ownerId)
    {
        var user = await DbContext.Users.Include(u => u.Cars).FirstOrDefaultAsync(u => u.Id == ownerId);
        if (user is null)
            throw new Exception($"User {ownerId} not found");

        return user.Cars;
    }
}