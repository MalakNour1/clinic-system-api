using ClinicSystem.Api.Contexts;
using ClinicSystem.Api.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Api.Extensions;

public static class ProgramExtensions
{
    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        /*
        - To be able to apply explicit injection , you need first to create the container that 
         has all the registered services manually .
        - app.Services.CreateScope(); creates obj from the dependency inj container manual.
        - This obj will have all the registered services that we taught him in the beginning of the program.
        - (registered services, like what?) AddControllers() / AddDbContext<>
        - ServiceProvider gives us what we want without dealing directly.
         and he wouldn't provide from the container unless we registered already 
         what we ask for in the (container)program. 
         */
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();
        
        // Seeding only if no pending migrations 
        var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

        if (pending.Count > 0)
        {
           await dbContext.Database.MigrateAsync(); // apply them
           logger.LogInformation("Migrated {Count} migrations", pending.Count);
        }
        
        var folderPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding" , "Files");
        await ClinicDataSeeder.DataSeeder(dbContext, folderPath, logger);
        await DoctorDataSeeder.DataSeeder(dbContext, folderPath, logger);
    }
    
}