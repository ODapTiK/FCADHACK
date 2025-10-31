using MediatR;

namespace FCADHACK
{
    public class RemoveMessageCommand : IRequest
    {
        public long UserId { get; set; }
    }
}
