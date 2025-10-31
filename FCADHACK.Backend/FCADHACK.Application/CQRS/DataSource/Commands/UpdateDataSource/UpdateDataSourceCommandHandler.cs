using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FCADHACK
{
    public class UpdateDataSourceCommandHandler : IRequestHandler<UpdateDataSourceCommand>
    {
        private readonly IFCADHACKDbContext _dbContext;
        public UpdateDataSourceCommandHandler(IFCADHACKDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Handle(UpdateDataSourceCommand request, CancellationToken cancellationToken)
        {
            var source = await _dbContext.DataSources.FirstOrDefaultAsync(x => x.Name == request.Name, cancellationToken);
            if (source == null) throw new EntityNotFoundException(nameof(DataSource), request.Name);

            source.IsActive = request.IsActive;
            source.Source = request.Source; 

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
