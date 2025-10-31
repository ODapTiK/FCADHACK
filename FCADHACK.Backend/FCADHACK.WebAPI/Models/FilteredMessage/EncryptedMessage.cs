using AutoMapper;
using System.ComponentModel.DataAnnotations;
using TravelAgency;

namespace FCADHACK
{
    public class EncryptedMessage : IMapWith<FilteredMessage>
    {
        public string Message { get; set; } = string.Empty;
        public string SupportLevel { get; set; } = string.Empty;
        public long UserId { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Endpoint { get; set; } = string.Empty;
        public List<string> AdditionalInfo { get; set; } = new List<string>();
        public DateTime AdditionDateTime { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<FilteredMessage, EncryptedMessage>()
                .ForMember(dto => dto.Message, opt => opt.MapFrom(msg => msg.Message))
                .ForMember(dto => dto.SupportLevel, opt => opt.MapFrom(msg => msg.SupportLevel))
                .ForMember(dto => dto.UserId, opt => opt.MapFrom(msg => msg.UserId))
                .ForMember(dto => dto.Login, opt => opt.MapFrom(msg => msg.Login))
                .ForMember(dto => dto.Email, opt => opt.MapFrom(msg => msg.Email))
                .ForMember(dto => dto.Endpoint, opt => opt.MapFrom(msg => msg.Endpoint))
                .ForMember(dto => dto.AdditionalInfo, opt => opt.MapFrom(msg => msg.AdditionalInfo))
                .ForMember(dto => dto.AdditionDateTime, opt => opt.MapFrom(msg => msg.AdditionDateTime));
        }
    }
}
