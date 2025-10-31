using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FCADHACK
{
    public class AdminAuthentificationQueryHandler : IRequestHandler<AdminAuthentificationQuery, string>
    {
        private readonly IFCADHACKDbContext _dbContext;
        private readonly IDataEncryptor _encryptor;
        private readonly IJwtProvider _jwtProvider;
        public AdminAuthentificationQueryHandler(IFCADHACKDbContext dbContext, IDataEncryptor encryptor, IJwtProvider jwtProvider)
        {
            _dbContext = dbContext;
            _encryptor = encryptor;
            _jwtProvider = jwtProvider;
        }

        public async Task<string> Handle(AdminAuthentificationQuery request, CancellationToken cancellationToken)
        {
            var admin = await _dbContext.Admins.FirstOrDefaultAsync(x => x.Login == request.Login);
            if (admin == null) throw new AuthentificationException(nameof(Admin), request.Login);
            else if(!_encryptor.VerifyData(admin.Password, request.Password)) throw new AuthentificationException(nameof(Admin), request.Password);

            return _jwtProvider.GenerateAccessToken(admin);
        }
    }
}
