using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FCADHACK
{
    public class RemoveDataSourceCommandHandler : IRequestHandler<RemoveDataSourceCommand>
    {
        private readonly IFCADHACKDbContext _dbContext;
        public RemoveDataSourceCommandHandler(IFCADHACKDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Handle(RemoveDataSourceCommand request, CancellationToken cancellationToken)
        {
            var source = await _dbContext.DataSources.FirstOrDefaultAsync(x => x.Name == request.Name, cancellationToken);
            if (source == null) throw new EntityNotFoundException(nameof(DataSource), request.Name);

            _dbContext.DataSources.Remove(source);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
