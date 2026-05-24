using Microsoft.EntityFrameworkCore;
using TechnicalExamination.Application.Services.Cars;
using TechnicalExamination.Application.Services.Users;
using TechnicalExamination.Domain.Cars;
using TechnicalExamination.Domain.Users;
using TechnicalExamination.Repository.DB;
using TechnicalExamination.Repository.Repositories;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();
app.Run();

