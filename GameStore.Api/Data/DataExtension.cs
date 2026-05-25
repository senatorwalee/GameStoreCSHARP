using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        //create a scope
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        dbContext.Database.Migrate();
    }

    public static void AddGameStoreDb(this WebApplicationBuilder builder)
    {
        var conString = "Data Source=GameStore.db";
        builder.Services.AddSqlite<GameStoreContext>(conString, 
        optionsAction: options => options.UseSeeding((context, _) =>
            {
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