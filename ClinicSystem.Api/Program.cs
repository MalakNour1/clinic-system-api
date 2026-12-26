using ClinicSystem.Api.Contexts;
using ClinicSystem.Api.Extensions;
using ClinicSystem.Api.Profiles;
using ClinicSystem.Api.Repositories.Contract;
using ClinicSystem.Api.Repositories.Implementation;
using ClinicSystem.Api.Services.Contract;
using ClinicSystem.Api.Services.Implementation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ClinicDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped(typeof(IGenericRepository<>) , typeof(GenericRepository<>)); // Repository Layer
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<IClinicService, ClinicService>(); // Service Layer
builder.Services.AddScoped<IDoctorService, DoctorService>(); 
builder.Services.AddAutoMapper(x =>
{
    x.AddProfile(new MappingProfile());
});


var app = builder.Build();
await app.MigrateAndSeedAsync(); // before app.Run();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();