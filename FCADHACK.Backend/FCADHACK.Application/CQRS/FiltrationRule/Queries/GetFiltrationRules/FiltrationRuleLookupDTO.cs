using AutoMapper;
using TravelAgency;

namespace FCADHACK
{
    public class FiltrationRuleLookupDTO : IMapWith<FiltrationRule>
    {
        public string Name { get; set; } = string.Empty;
        public string RegularExpression { get; set; } = string.Empty;
        public string FiltrationType { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<FiltrationRule, FiltrationRuleLookupDTO>()
                .ForMember(dto => dto.Name, opt => opt.MapFrom(rule => rule.Name))
                .ForMember(dto => dto.RegularExpression, opt => opt.MapFrom(rule => rule.RegularExpression))
                .ForMember(dto => dto.FiltrationType, opt => opt.MapFrom(rule => rule.FiltrationType))
                .ForMember(dto => dto.IsActive, opt => opt.MapFrom(rule => rule.IsActive));
        }
    }
}
