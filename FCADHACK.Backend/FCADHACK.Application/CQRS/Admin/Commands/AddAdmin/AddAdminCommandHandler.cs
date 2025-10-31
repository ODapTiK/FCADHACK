
using MediatR;

namespace FCADHACK
{
    public class AddAdminCommandHandler : IRequestHandler<AddAdminCommand, Guid>
    {
        private readonly IFCADHACKDbContext _dbContext;
        private readonly IDataEncryptor _dataEncryptor;
        public AddAdminCommandHandler(IFCADHACKDbContext dbContext, IDataEncryptor dataEncryptor)
        {
            _dbContext = dbContext;
            _dataEncryptor = dataEncryptor;
        }

        public async Task<Guid> Handle(AddAdminCommand request, CancellationToken cancellationToken)
        {
            var admin = new Admin()
            {
                Id = Guid.NewGuid(),
                Login = request.Login,
                Password = _dataEncryptor.GenerateEncryptedData(request.Password)
            };

            await _dbContext.Admins.AddAsync(admin);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return admin.Id;
        }
    }
}
