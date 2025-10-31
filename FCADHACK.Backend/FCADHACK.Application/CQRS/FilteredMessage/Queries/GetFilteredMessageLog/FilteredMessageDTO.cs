using AutoMapper;
using TravelAgency;

namespace FCADHACK
{
    public class FilteredMessageDTO : IMapWith<FilteredMessage>
    {
        public long UserId { get; set; }
        public string SupportLevel { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Endpoint { get; set; } = string.Empty;
        public DateTime AdditionDateTime { get; set; }
        public List<string> AdditionalInfo { get; set; } = [];

        public void Mapping(Profile profile)
        {
            profile.CreateMap<FilteredMessage, FilteredMessageDTO>()
                .ForMember(dto => dto.Message, opt => opt.MapFrom(source => source.Message))
                .ForMember(dto => dto.UserId, opt => opt.MapFrom(source => source.UserId))
                .ForMember(dto => dto.SupportLevel, opt => opt.MapFrom(source => source.SupportLevel))
                .ForMember(dto => dto.Login, opt => opt.MapFrom(source => source.Login))
                .ForMember(dto => dto.Email, opt => opt.MapFrom(source => source.Email))
                .ForMember(dto => dto.Endpoint, opt => opt.MapFrom(source => source.Endpoint))
                .ForMember(dto => dto.AdditionDateTime, opt => opt.MapFrom(source => source.AdditionDateTime))
                .ForMember(dto => dto.AdditionalInfo, opt => opt.MapFrom(source => source.AdditionalInfo));
        }
    }
}
