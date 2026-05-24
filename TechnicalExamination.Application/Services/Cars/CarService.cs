using TechnicalExamination.Application.Dtos;
using TechnicalExamination.Application.Services.Cars.CarExtensions;
using TechnicalExamination.Domain.Cars;

namespace TechnicalExamination.Application.Services.Cars;


public class CarService(ICarRepository carRepository) : ICarService
{
    public async Task<List<CarDto>> GetAllCarsAsync(int page, int pageSize)
    {
        var cars = await carRepository.GetAllAsync(page, pageSize);
        return cars.Select(c=>c.ToDto()).ToList();
    }

    public async Task<CarDto> GetCarByIdAsync(int carId)
    {
        var car = await carRepository.GetByIdAsync(carId);
        if (car is null)
            throw new ArgumentException($"Car with id {carId} not found");
        
        return car.ToDto();
    }

    public async Task<List<CarDto>> GetCarsByOwnerIdAsync(int ownerId)
    {
        var cars = await carRepository.GetCarsByOwnerIdAsync(ownerId);
        return cars.Select(c=>c.ToDto()).ToList();
    }

    public async Task AddCarAsync(CarDto carDto)
    {
        var car = carDto.TOCar();
        await carRepository.AddAsync(car);
        
    }

    public async Task<CarDto> GetCarByCarIdAsync(string carId)
    {
        var car = await carRepository.GetCarByCarIdAsync(carId);
        if(car is null)
            throw new ArgumentException($"Car with id {carId} not found");
        
        return car.ToDto();
    }
}