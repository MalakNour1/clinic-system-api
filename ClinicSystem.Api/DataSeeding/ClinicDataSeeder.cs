using System.Text.Json;
using System.Text.Json.Serialization;
using ClinicSystem.Api.Contexts;
using ClinicSystem.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Api.DataSeeding;

public static class ClinicDataSeeder
{
    public static async Task DataSeeder
        (ClinicDbContext dbContext, string folderPath,
            ILogger logger, CancellationToken ct = default)
    {
        if (!await dbContext.Clinics.AnyAsync()) // Empty Table ? True -> Seed
        {
            var clinics = LoadDataFromJson<Clinic>(folderPath , "clinics.json");
            dbContext.AddRange(clinics); // Just marked their states to "Added"
            logger.LogInformation($"Seeded Clinics : {clinics.Count()}");
        }

        if (dbContext.ChangeTracker.HasChanges())
        {
            await dbContext.SaveChangesAsync(ct); // Actual Insertion 
        }
    }

    private static List<T> LoadDataFromJson<T>(string folderPath, string fileName)
    {
        var filePath = Path.Combine(folderPath, fileName); // Full File Path
       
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