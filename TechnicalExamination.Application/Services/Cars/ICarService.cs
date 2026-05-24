using TechnicalExamination.Application.Dtos;

namespace TechnicalExamination.Application.Services.Cars;

public interface ICarService
{

    public Task<CarDto> GetCarByIdAsync(int carId);
    public Task<List<CarDto>> GetCarsByOwnerIdAsync(int ownerId);
    public Task  AddCarAsync(CarDto carDto);
    public Task<CarDto> GetCarByCarIdAsync(string carId);
}