using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FCADHACK
{
    public class RemoveFiltrationRuleCommandHandler : IRequestHandler<RemoveFiltrationRuleCommand>
    {
        private readonly IFCADHACKDbContext _dbContext;
        private readonly IRedisService<FiltrationRule> _redisDb;
        public RemoveFiltrationRuleCommandHandler(IFCADHACKDbContext dbContext, IRedisService<FiltrationRule> redisDb)
        {
            _dbContext = dbContext;
            _redisDb = redisDb;
        }

        public async Task Handle(RemoveFiltrationRuleCommand request, CancellationToken cancellationToken)
        {
            var rule = await _dbContext.FiltrationRules.FirstOrDefaultAsync(x => x.Name == request.Name, cancellationToken);
            if (rule == null) throw new EntityNotFoundException(nameof(FiltrationRule), request.Name);
            await _redisDb.RemoveCacheValue(rule.Name);
            _dbContext.FiltrationRules.Remove(rule);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
