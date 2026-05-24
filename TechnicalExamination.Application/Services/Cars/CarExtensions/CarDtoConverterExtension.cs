using TechnicalExamination.Application.Dtos;
using TechnicalExamination.Domain.Cars;

namespace TechnicalExamination.Application.Services.Cars.CarExtensions;

public static class CarDtoConverterExtension
{
    public static CarDto ToDto(this Car car)
    {
        if (car.OwnerId is null)
            return new CarDto(car.CarId);
        return new CarDto(car.CarId, car.OwnerId, car.Owner!.Username);
    }

    public static Car TOCar(this CarDto carDto)
    {
        return new Car()
        {
            CarId = carDto.CarId,
            OwnerId = carDto.OwnerId
        };
    }
}