using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Endpoints;
using GameStore.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;

// Create a WebApplication builder to configure services and middleware.
var builder = WebApplication.CreateBuilder(args);

// Add custom services: validation and database configuration.
builder.Services.AddValidation();
builder.AddGameStoreDb();

// Build the WebApplication with the configured services.
var app = builder.Build();

// Map API endpoints for games and genres.
app.MapGamesEndpoints();
app.MapGenreEndpoints();

// Apply any pending database migrations.
app.MigrateDb();

// Start the application and listen for HTTP requests.
app.Run();
