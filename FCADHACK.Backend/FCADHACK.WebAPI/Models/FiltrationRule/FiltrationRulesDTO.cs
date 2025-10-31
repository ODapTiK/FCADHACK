namespace FCADHACK
{
    public class FiltrationRulesDTO
    {
        public List<FiltrationRuleDTO> Added { get; set; } = [];
        public List<FiltrationRuleDTO> Changed { get; set; } = [];
        public List<string> Deleted { get; set; } = [];
    }
}
