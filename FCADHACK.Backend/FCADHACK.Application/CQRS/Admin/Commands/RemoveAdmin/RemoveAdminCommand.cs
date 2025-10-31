using MediatR;

namespace FCADHACK
{
    public class RemoveAdminCommand : IRequest
    {
        public string Login { get; set; } = string.Empty;
    }
}
