using MediatR;

namespace FCADHACK
{
    public class AddDataSourceCommandHandler : IRequestHandler<AddDataSourceCommand, Guid>
    {
        private readonly IFCADHACKDbContext _dbContext;
        public AddDataSourceCommandHandler(IFCADHACKDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Guid> Handle(AddDataSourceCommand request, CancellationToken cancellationToken)
        {
            var source = new DataSource()
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Source = request.Source,
                IsActive = request.IsActive
            };

            await _dbContext.DataSources.AddAsync(source, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return source.Id;
        }
    }
}
