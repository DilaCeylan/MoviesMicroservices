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
    public class GenreUpdateRequest : Record, IRequest<CommandResponse>
    {
        // Copy all the non navigation properties from Genre entity.
        // Name can't be null and can be maximum 50 characters.
        [Required, StringLength(50)]
        public string Name { get; set; }
    }

    // GenreUpdateHandler class injects the DbContext instance for
    // querying and updating an existing genre in the Genres database
    // table.
    public class GenreUpdateHandler : DbService<Genre>,
        IRequestHandler<GenreUpdateRequest, CommandResponse>
    {
        // Constructor that passes the injected DbContext instance
        // to the DbService base class constructor.
        public GenreUpdateHandler(DbContext db) : base(db)
        {
        }

        // Updates an existing genre in the Genres database table if a
        // genre with the same name other than the genre request record
        // doesn't exist.
        public async Task<CommandResponse> Handle(GenreUpdateRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery()
                .AnyAsync(genreEntity => genreEntity.Id != request.Id &&
                    genreEntity.Name == request.Name.Trim(),
                        cancellationToken))
                return Error($"{request.Name} genre exists!");

            // Get the Genre entity by ID from the Genres database table
            // and check whether it is null or not.
            var genreEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (genreEntity is null)
                return Error("Genre not found!");

            genreEntity.Name = request.Name.Trim();
            await DbUpdateAsync(genreEntity, cancellationToken);

            return Success(genreEntity.Id,
                $"{genreEntity.Name} genre updated successfully.");
        }
    }
}
