using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;
using Movies.APP.Features.Movies;

namespace Movies.APP.Features.Directors
{
    // Request properties are created according to the data that
    // will be retrieved from APIs.
    public class DirectorQueryRequest : Record,
        IRequest<IQueryable<DirectorQueryResponse>>
    {
    }

    // Response properties are created according to the data to be
    // presented in API responses.
    public class DirectorQueryResponse : Record
    {
        // Copy all the non navigation properties from Director entity.
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public bool IsRetired { get; set; }



        // Add the new properties ending with R declaring Response
        // for custom properties or formatted string value properties.
        // FirstName + " " + LastName concatenated value.
        public string FullNameR { get; set; }

        public string IsRetiredR { get; set; }

        // Way 1: Map primitive type properties for basic information.
        public string MovieNamesR { get; set; }

        // Property value for the count of the movies of the director.
        public int MovieCountR { get; set; }

        // Way 2: Map complex type object for more information.
        // Either Way 1, Way 2 or both can be used.
        public List<MovieQueryResponse> MoviesR { get; set; }
    }

    // DirectorQueryHandler inherits the DbService class for Director entity
    // type, therefore Director entity database operations of the DbService
    // class can be used in this class.
    public class DirectorQueryHandler : DbService<Director>,
        IRequestHandler<DirectorQueryRequest, IQueryable<DirectorQueryResponse>>
    {
        // Constructor that passes the injected DbContext instance
        // to the DbService base class constructor.
        public DirectorQueryHandler(DbContext db) : base(db)
        {
        }

        // Overrides the base virtual DbQuery method to include
        // Movie entities data to the query and orders the query
        // by Director entity FirstName then LastName ascending.
        protected override IQueryable<Director> DbQuery()
        {
            return base.DbQuery() // "select * from Directors" entity query.
                .Include(d => d.Movies) // Includes the relational
                                        // Movie entities data.
                .OrderBy(d => d.FirstName)
                .ThenBy(d => d.LastName);
            // d: Director entity delegate.
        }

        // Gets the updated query from the DbQuery method then projects
        // the Director entities to director query responses and returns the
        // DirectorQueryResponse query.
        public Task<IQueryable<DirectorQueryResponse>> Handle(
            DirectorQueryRequest request, CancellationToken cancellationToken)
        {
            var query = DbQuery().Select(d => new DirectorQueryResponse
            {
                // Map each Director entity property to
                // DirectorQueryResponse property.
                Id = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                IsRetired = d.IsRetired,
                FullNameR = d.FirstName + " " + d.LastName,
                IsRetiredR = d.IsRetired ? "Yes" : "No",
                // Way 1: Map primitive type data for basic information.
                MovieNamesR = string.Join(", ", d.Movies
                    .OrderBy(m => m.Name).Select(m => m.Name)),
                MovieCountR = d.Movies.Count,
                // Way 2: Map complex type object for more information.
                MoviesR = d.Movies.OrderBy(m => m.Name)
                    .Select(m => new MovieQueryResponse
                    {
                        // Map each Movie entity property to
                        // DirectorQueryResponse's MovieQueryResponse property.
                        Id = m.Id,
                        Name = m.Name,
                        ReleaseDate = m.ReleaseDate,
                        TotalRevenue = m.TotalRevenue,
                        DirectorId = m.DirectorId,
                        ReleaseDateR = m.ReleaseDate.HasValue ?
                            m.ReleaseDate.Value.ToShortDateString() :
                            string.Empty,
                        TotalRevenueR = m.TotalRevenue.ToString("C2")
                    }).ToList()
            });
            // d: Director entity delegate, m: Movie entity delegate.

            return Task.FromResult(query);
        }
    }
}
