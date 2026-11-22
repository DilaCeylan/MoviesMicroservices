using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Movies.APP.Domain;

namespace Movies.APP.Features.Genres
{
    // Request properties are created according to the data that
    // will be retrieved from APIs.
    public class GenreAddRequest : Record, IRequest<CommandResponse>
    {
        // Copy all the non navigation properties from Genre entity.
        // Name can't be null and can be maximum 50 characters.
        [Required, StringLength(50)]
        public string Name { get; set; }

        // Since we won't update the relational movie data (MovieGenres)
        // through the request, we don't need the MovieIds property here.
    }

    // GenreAddHandler class injects the DbContext instance for
    // querying and inserting a new genre to the Genres database table.
    // The Handle method checks whether the genre with the same trimmed and
    // case sensitive name exists in the Genres database table first.
    // If it doesn't exist, inserts the Genre entity mapped from the
    // GenreAddRequest instance to the Genres database table.
    public class GenreAddHandler : DbService<Genre>,
        IRequestHandler<GenreAddRequest, CommandResponse>
    {
        // Constructor that passes the injected DbContext instance
        // to the DbService base class constructor.
        public GenreAddHandler(DbContext db) : base(db)
        {
        }

        // Inserts a new genre to the Genres database table if a
        // genre with the same name doesn't exist.
        public async Task<CommandResponse> Handle(GenreAddRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery()
                .AnyAsync(genreEntity =>
                    genreEntity.Name == request.Name.Trim(),
                        cancellationToken))
                return Error(request.Name + " genre exists!");

            var genreEntity = new Genre
            {
                Name = request.Name.Trim()
            };
            await DbAddAsync(genreEntity, cancellationToken);

            // Entity's Id value will be updated by the database
            // after the insert operation.
            return Success(genreEntity.Id, genreEntity.Name +
                " genre created successfully.");
        }
    }
}
