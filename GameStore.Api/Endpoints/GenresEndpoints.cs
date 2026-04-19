using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Endpoints;

public static class GenresEndpoints
{
    public static void MapGenresEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/genres");

        //GET /genres
        group.MapGet("/", async (GameStoreContext dbContext) =>
            await dbContext.Genres
            .Select(genre => new GenreDto(genre.Id, genre.Name))
            .AsNoTracking()
            .ToListAsync()
        );

        //GET /genres /id
        group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            var genre = await dbContext.Genres.FindAsync(id);

            return genre is null ? Results.NotFound() : Results.Ok(
                new GenreDto(
                    genre.Id,
                    genre.Name
                )
            );
        }).WithName("Genre");

        group.MapPost("/", async(CreateGenreDto newGenre, GameStoreContext dbContext) =>
        {
            Genre genre = new()
            {
                Name = newGenre.Name
            };

            dbContext.Genres.Add(genre);
            await dbContext.SaveChangesAsync();

            GenreDto genreDto = new(
                genre.Id,
                genre.Name
            );

            return Results.CreatedAtRoute("Genre", genreDto);
        });

        group.MapPut("/{id}", async(int id, UpdateGenreDto updateGenre, GameStoreContext dbContext) =>
        {
            var existingGenre = await dbContext.Genres.FindAsync(id);

            if(existingGenre is null)
            {
                return Results.NotFound();
            }

            existingGenre.Name = updateGenre.Name;

            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });

        group.MapDelete("/{id}", async(int id, GameStoreContext dbContext) =>
        {
            await dbContext.Genres
            .Where(genre => genre.Id == id)
            .ExecuteDeleteAsync();

            return Results.NoContent();
        });
    }
}
