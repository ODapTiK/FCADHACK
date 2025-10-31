

using MediatR;

namespace FCADHACK
{
    public class AddAdminCommand : IRequest<Guid>
    {
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
