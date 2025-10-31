using MediatR;

namespace FCADHACK
{
    public class AddFiltrationRuleCommandHandler : IRequestHandler<AddFiltrationRuleCommand, Guid>
    {
        private readonly IFCADHACKDbContext _dbContext;
        private readonly IRedisService<FiltrationRule> _redisDb;
        public AddFiltrationRuleCommandHandler(IFCADHACKDbContext dbContext, IRedisService<FiltrationRule> redisDb)
        {
            _dbContext = dbContext;
            _redisDb = redisDb;
        }

        public async Task<Guid> Handle(AddFiltrationRuleCommand request, CancellationToken cancellationToken)
        {
            var rule = new FiltrationRule()
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                RegularExpression = request.RegularExpression,
                FiltrationType = request.FiltrationType,
                IsActive = request.IsActive
            };
            await _redisDb.SetCacheValue(rule.Name, rule);
            await _dbContext.FiltrationRules.AddAsync(rule);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return rule.Id;
        }
    }
}
