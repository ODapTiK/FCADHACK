using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FCADHACK
{
    public class GetFiltrationRulesQueryHandler : IRequestHandler<GetFiltrationRulesQuery, FiltrationRulesVM>
    {
        private readonly IFCADHACKDbContext _dbContext;
        private readonly IRedisService<FiltrationRule> _redisDb;
        private readonly IMapper _mapper;

        public GetFiltrationRulesQueryHandler(IFCADHACKDbContext dbContext, IMapper mapper, IRedisService<FiltrationRule> redisDb)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _redisDb = redisDb;
        }

        public async Task<FiltrationRulesVM> Handle(GetFiltrationRulesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                if (!_redisDb.IsConnected()) throw new RedisConnectionException(nameof(_redisDb), _redisDb.IsConnected());
                var rules = await _redisDb.GetAllCacheValues();
                var rulesList = new List<FiltrationRuleLookupDTO>();
                foreach (var rule in rules)
                {
                    rulesList.Add(_mapper.Map<FiltrationRuleLookupDTO>(rule));
                }

                return new FiltrationRulesVM { FiltrationRules = rulesList };
            }
            catch (RedisConnectionException)
            {
                var rules = await _dbContext.FiltrationRules
                    .ProjectTo<FiltrationRuleLookupDTO>(_mapper.ConfigurationProvider)
                    .ToListAsync(cancellationToken);
                return new FiltrationRulesVM { FiltrationRules = rules };
            }
        }
    }
}
