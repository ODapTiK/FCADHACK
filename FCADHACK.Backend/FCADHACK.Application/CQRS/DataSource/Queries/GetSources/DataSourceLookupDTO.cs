using AutoMapper;
using TravelAgency;

namespace FCADHACK
{
    public class DataSourceLookupDTO : IMapWith<DataSource>
    {
        public string Name { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<DataSource, DataSourceLookupDTO>()
                .ForMember(dto => dto.Name, opt => opt.MapFrom(source => source.Name))
                .ForMember(dto => dto.Source, opt => opt.MapFrom(source => source.Source))
                .ForMember(dto => dto.IsActive, opt => opt.MapFrom(source => source.IsActive));
        }
    }
}
