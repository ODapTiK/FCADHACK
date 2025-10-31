using StackExchange.Redis;
using System.Collections;

namespace FCADHACK
{
    public class FiltrationRuleRedisService : IRedisService<FiltrationRule>
    {
        private readonly ConnectionMultiplexer _Redis;
        private readonly string _redisConnectionString;
        public FiltrationRuleRedisService(IConfiguration configuration)
        {
            _redisConnectionString = configuration.GetConnectionString("Redis");
            _Redis = ConnectionMultiplexer.Connect(_redisConnectionString);
        }

        public async Task SetCacheValue(string key, FiltrationRule value)
        {
            var db = _Redis.GetDatabase();
            var hashEntries = new HashEntry[]
            {
                new("RegularExpression", value.RegularExpression),
                new("FiltrationType", value.FiltrationType),
                new("IsActive", value.IsActive.ToString())
            };
            await db.HashSetAsync(key, hashEntries);
        }

        public async Task<FiltrationRule> GetCacheValue(string key)
        {
            var db = _Redis.GetDatabase();
            if (db.KeyExists(key))
            {
                var regularExpression = (await db.HashGetAsync(key, "RegularExpression")).ToString();
                var filtrationType = (await db.HashGetAsync(key, "FiltrationType")).ToString();
                var isActive = bool.Parse((await db.HashGetAsync(key, "IsActive")).ToString());
                return new FiltrationRule
                {
                    Name = key,
                    RegularExpression = regularExpression,
                    FiltrationType = filtrationType,
                    IsActive = isActive
                };
            }
            else throw new EntityNotFoundException(nameof(FiltrationRule), key);
        }

        public async Task RemoveCacheValue(string key)
        {
            var db = _Redis.GetDatabase();
            if (db.KeyExists(key))
            {
                await db.KeyDeleteAsync(key);
            }
            else throw new EntityNotFoundException(nameof(Task), key);
        }

        public async Task<List<FiltrationRule>> GetAllCacheValues()
        {
            var server = _Redis.GetServer(_redisConnectionString);
            var keys = server.Keys();
            var rules = new List<FiltrationRule>();
            foreach (var key in keys)
            {
                rules.Add(await GetCacheValue(key));
            }
            return rules;
        }
        public bool IsConnected() => _Redis.IsConnected;
    }
}
