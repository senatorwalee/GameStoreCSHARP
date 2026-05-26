using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

/// <summary>
/// Provides extension methods for data-related configurations.
/// </summary>
public static class DataExtensions
{
    /// <summary>
    /// Applies any pending database migrations.
    /// </summary>
    /// <param name="app">The WebApplication instance.</param>
    public static void MigrateDb(this WebApplication app)
    {
        // Create a scope to resolve services.
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        dbContext.Database.Migrate();
    }

    /// <summary>
    /// Adds the GameStore database context and seeds initial data.
    /// </summary>
    /// <param name="builder">The WebApplicationBuilder instance.</param>
    public static void AddGameStoreDb(this WebApplicationBuilder builder)
    {
        var conString = builder.Configuration.GetConnectionString("GameStore");
        builder.Services.AddSqlite<GameStoreContext>(conString, 
        optionsAction: options => options.UseSeeding((context, _) =>
            {
                // Seed the database with genres if none exist.
                if (!context.Set<Genre>().Any())
                {
                    context.Set<Genre>().AddRange(
                    new Genre {Name = "Fighting"},
                    new Genre {Name = "Racing"},
                    new Genre {Name = "Sports"},
                    new Genre {Name = "RPG"}
        );
        context.SaveChanges();
    }
})
);
    }
}