using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FCADHACK
{
    public class GetFilteredMessageLogQueryHandler : IRequestHandler<GetFilteredMessageLogQuery, FilteredMessageLogVM>
    {
        private readonly IFCADHACKDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetFilteredMessageLogQueryHandler(IFCADHACKDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<FilteredMessageLogVM> Handle(GetFilteredMessageLogQuery request, CancellationToken cancellationToken)
        {
            var filteredMessageLog = await _dbContext.FilteredMessageLog
                .ProjectTo<FilteredMessageDTO>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return new FilteredMessageLogVM { FilteredMessageLog = filteredMessageLog };
        }
    }
}
