using MediatR;

namespace FCADHACK
{
    public class RemoveFiltrationRuleCommand : IRequest
    {
        public string Name { get; set; } = string.Empty;
    }
}
