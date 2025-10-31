using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FCADHACK
{
    public class UpdateFiltrationRuleCommandHandler : IRequestHandler<UpdateFiltrationRuleCommand>
    {
        private readonly IFCADHACKDbContext _dbContext;
        private readonly IRedisService<FiltrationRule> _redisDb;
        public UpdateFiltrationRuleCommandHandler(IFCADHACKDbContext dbContext, IRedisService<FiltrationRule> redisDb)
        {
            _dbContext = dbContext;
            _redisDb = redisDb;
        }

        public async Task Handle(UpdateFiltrationRuleCommand request, CancellationToken cancellationToken)
        {
            var rule = await _dbContext.FiltrationRules.FirstOrDefaultAsync(x => x.Name == request.Name, cancellationToken);
            if (rule == null) throw new EntityNotFoundException(nameof(FiltrationRule), request.Name);

            rule.RegularExpression = request.RegularExpression;
            rule.FiltrationType = request.FiltrationType;
            rule.IsActive = request.IsActive;
            await _redisDb.SetCacheValue(rule.Name, rule);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
