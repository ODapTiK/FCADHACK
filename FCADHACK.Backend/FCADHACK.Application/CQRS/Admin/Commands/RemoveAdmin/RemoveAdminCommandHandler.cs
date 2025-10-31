using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FCADHACK
{
    public class RemoveAdminCommandHandler : IRequestHandler<RemoveAdminCommand>
    {
        private readonly IFCADHACKDbContext _dbContext;
        public RemoveAdminCommandHandler(IFCADHACKDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task Handle(RemoveAdminCommand request, CancellationToken cancellationToken)
        {
            var admin = await _dbContext.Admins.FirstOrDefaultAsync(x => x.Login == request.Login, cancellationToken);
            if (admin == null) throw new EntityNotFoundException(nameof(Admin), request.Login);

            _dbContext.Admins.Remove(admin);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
