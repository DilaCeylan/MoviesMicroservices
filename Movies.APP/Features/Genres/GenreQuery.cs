using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;

namespace Movies.APP.Features.Genres
{
    // This class represents a MediatR request for querying genres.
    // Inherits from Record and specifies the expected response
    // type as IQueryable of GenreQueryResponse to be presented
    // as a list or a single item in APIs.
    public class GenreQueryRequest : Record,
        IRequest<IQueryable<GenreQueryResponse>>
    {
        // Optionally properties may be defined here for
        // filtering, ordering or pagination.
    }

    // Represents the response model (DTO: Data Transfer Object)
    // for querying Genre entities.
    public class GenreQueryResponse : Record
    {
        // Copy all the non navigation properties from Genre entity.
        public string Name { get; set; }
    }

    // Inherits the DbService class for Genre entity type,
    // therefore Genre entity database operations of the DbService
    // class can be used in this class.
    // This class also implements the Mediator interface for types
    // GenreQueryRequest and IQueryable of GenreQueryResponse.
    public class GenreQueryHandler : DbService<Genre>,
        IRequestHandler<GenreQueryRequest, IQueryable<GenreQueryResponse>>
    {
        // Constructor that passes the injected DbContext instance
        // to the DbService base class constructor.
        public GenreQueryHandler(DbContext db) : base(db)
        {
        }

        // Orders the query by Genre entity Name property ascending.
        protected override IQueryable<Genre> DbQuery()
        {
            return base.DbQuery().OrderBy(g => g.Name);
            // g: Genre entity delegate.
        }

        // Gets the Genre entity query then projects the Genre
        // entity query to the GenreQueryResponse query and returns it.
        public Task<IQueryable<GenreQueryResponse>> Handle(
            GenreQueryRequest request, CancellationToken cancellationToken)
        {
            var query =
                DbQuery() // "select * from Genres" entity query.
                .Select(genreEntity => new GenreQueryResponse()
                {
                    Id = genreEntity.Id,
                    Name = genreEntity.Name
                }); // Map each Genre entity property
                    // to GenreQueryResponse property.

            // Return the task to be awaited by the caller to get the
            // IQueryable of type GenreQueryResponse query.
            return Task.FromResult(query);
        }
    }
}
