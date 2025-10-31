using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FCADHACK
{
    public class RemoveMessageCommandHandler : IRequestHandler<RemoveMessageCommand>
    {
        private readonly IFCADHACKDbContext _dbContext;
        public RemoveMessageCommandHandler(IFCADHACKDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Handle(RemoveMessageCommand request, CancellationToken cancellationToken)
        {
            var message = await _dbContext.FilteredMessageLog.FirstOrDefaultAsync(x => x.UserId == request.UserId, cancellationToken);
            if (message == null) throw new EntityNotFoundException(nameof(RemoveMessageCommand), request.UserId);

            _dbContext.FilteredMessageLog.Remove(message);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
