using MediatR;

namespace FCADHACK
{
    public class AddFilteredMessageCommandHandler : IRequestHandler<AddFilteredMessageCommand, Guid>
    {
        private readonly IFCADHACKDbContext _dbContext; 
        public AddFilteredMessageCommandHandler(IFCADHACKDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Guid> Handle(AddFilteredMessageCommand request, CancellationToken cancellationToken)
        {
            var filteredMessage = new FilteredMessage()
            {
                Id = Guid.NewGuid(),
                AdditionDateTime = request.AdditionDateTime,
                SupportLevel = request.SupportLevel,
                UserId = request.UserId,
                Message = request.Message,
                Login = request.Login,
                Email = request.Email,
                AdditionalInfo = request.AdditionalInfo,
                Endpoint = request.Endpoint
            };

            await _dbContext.FilteredMessageLog.AddAsync(filteredMessage);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return filteredMessage.Id;
        }
    }
}
