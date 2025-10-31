using MediatR;

namespace FCADHACK
{
    public class AddFilteredMessageCommand : IRequest<Guid>
    {
        public long UserId { get; set; }
        public string SupportLevel { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Endpoint { get; set; } = string.Empty;
        public DateTime AdditionDateTime { get; set; }
        public List<string> AdditionalInfo { get; set; } = [];
    }
}
