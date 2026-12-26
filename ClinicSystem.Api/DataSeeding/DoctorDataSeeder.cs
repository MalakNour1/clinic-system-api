using System.Text.Json;
using System.Text.Json.Serialization;
using ClinicSystem.Api.Contexts;
using ClinicSystem.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Api.DataSeeding;

public class DoctorDataSeeder
{
    public static async Task DataSeeder
    (ClinicDbContext dbContext, string folderPath,
        ILogger logger, CancellationToken ct = default)
    {
        if (!await dbContext.Doctors.AnyAsync(ct))
        {
            var doctors = LoadDataFromJson<Doctor>(folderPath , "doctors.json");
            dbContext.AddRange(doctors); 
            logger.LogInformation($"Seeded Doctors : {doctors.Count()}");
        }

        if (dbContext.ChangeTracker.HasChanges())
        {
            await dbContext.SaveChangesAsync(ct); 
        }
    }

    private static List<T> LoadDataFromJson<T>(string folderPath, string fileName)
    {
        var filePath = Path.Combine(folderPath, fileName);
       
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Seed File Not Found in Path : {filePath}");
        }

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        
        options.Converters.Add(new JsonStringEnumConverter());
        
        return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(filePath) , options) ?? [];
    }
}