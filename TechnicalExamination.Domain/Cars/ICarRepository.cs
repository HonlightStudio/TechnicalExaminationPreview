using TechnicalExamination.Domain.Base;

namespace TechnicalExamination.Domain.Cars;

public interface ICarRepository : IGenericRepository<Car>
{
    public Task ChangeOwnerAsync(int carId, int newOwnerId);
    public Task<Car?> GetCarByCarIdAsync(string carId);

    public Task<List<Car>> GetCarsByOwnerIdAsync(int ownerId);
}