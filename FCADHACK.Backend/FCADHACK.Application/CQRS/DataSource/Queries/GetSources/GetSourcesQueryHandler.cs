using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FCADHACK
{
    public class GetSourcesQueryHandler : IRequestHandler<GetSourcesQuery, DataSourcesVM>
    {
        private readonly IFCADHACKDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetSourcesQueryHandler(IFCADHACKDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<DataSourcesVM> Handle(GetSourcesQuery request, CancellationToken cancellationToken)
        {
            var sourcesList = await _dbContext.DataSources
                .ProjectTo<DataSourceLookupDTO>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return new DataSourcesVM { DataSources = sourcesList };
        }
    }
}
