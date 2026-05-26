using GameStore.Api.Data;
using GameStore.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Endpoints;

/// <summary>
/// Provides extension methods for mapping genre-related endpoints.
/// </summary>
public static class GenreEndpoint
{
    /// <summary>
    /// Maps the genre endpoints to the web application.
    /// </summary>
    /// <param name="app">The web application.</param>
    public static void MapGenreEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/genres");

        // GET /genres
        // Retrieves all genres from the database.
        group.MapGet("/", async(GameStoreContext dbContext) =>
        {
            return await dbContext.Genres.Select(
                genre => new GenreDto(
                    genre.Id,
                    genre.Name
                )
            ).AsNoTracking().ToListAsync();
        });
    }
}