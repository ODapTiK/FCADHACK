using MediatR;

namespace FCADHACK
{
    public class UpdateDataSourceCommand : IRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
