using MediatR;

namespace FCADHACK
{
    public class RemoveDataSourceCommand : IRequest
    {
        public string Name { get; set; } = string.Empty;
    }
}
