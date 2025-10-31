using MediatR;

namespace FCADHACK
{
    public class UpdateFiltrationRuleCommand : IRequest
    {
        public string Name { get; set; } = string.Empty;
        public string RegularExpression { get; set; } = string.Empty;
        public string FiltrationType { get; set; } = string.Empty;
        public bool IsActive { get; set; } 
    }
}
