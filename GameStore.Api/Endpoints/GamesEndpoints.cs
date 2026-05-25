using GameStore.Api.Dtos;

namespace GameStore.Api.Endpoints;


public static class GamesEndpoints
{
    const string GetGameEndpointName = "GetGame";
    public static readonly List<GameDto> games = [
    new (1, "Street Fighter", "Fighting", 19.99M, new DateOnly(1995,07,14)),
    new (2, "Mortal Kombat", "Fighting", 19.99M, new DateOnly(1995,07,14)),
    new (3, "Mario", "Adventure", 19.99M, new DateOnly(1995,07,14)),
];

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");
        //GET /games
        group.MapGet("/games", () => games);

        //GET /games/1
        group.MapGet("/{id}", (int id) =>
        {
            var game = games.Find(game => game.Id == id);
            return game is null ? Results.NotFound("Resource cant be found") : Results.Ok(game);

        })
            .WithName(GetGameEndpointName);


        //POST /games
        group.MapPost("/", (CreateGameDto newGame) =>
        {
            
            GameDto game = new(
                games.Count + 1,
                newGame.Name,
                newGame.Genre,
                newGame.Price,
                newGame.ReleaseDate
            );
            games.Add(game);

            return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game);
        });

        //PUT /games/1
        group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) =>
        {

            int index = games.FindIndex(game => game.Id == id);
            if (index == -1)
            {
                return Results.NotFound("Resource cant be found");
            }
            games[index] = new GameDto(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );

            return Results.NoContent();
        });

        //DELETE /games/1
        group.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll(game => game.Id == id);

            return Results.NoContent();
        });
    }
}