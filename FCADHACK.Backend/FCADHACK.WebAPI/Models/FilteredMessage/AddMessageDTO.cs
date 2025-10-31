using AutoMapper;
using System.ComponentModel.DataAnnotations;
using TravelAgency;

namespace FCADHACK
{
    public class AddMessageDTO : IMapWith<FilteredMessage>
    {
        [Required]
        public string Message { get; set; } = string.Empty;
        [Required]
        public string SupportLevel { get; set; } = string.Empty;
        [Required]
        public long UserId { get; set; }
        [Required]
        public string Login { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Endpoint { get; set; } = string.Empty;
        [Required]
        public string Timestamp { get; set; } = string.Empty;
        public Dictionary<string, string> AdditionalInfo { get; set; } = new Dictionary<string, string>();

        public void Mapping(Profile profile)
        {
            profile.CreateMap<FilteredMessage, AddMessageDTO>()
                .ForMember(dto => dto.Message, opt => opt.MapFrom(msg => msg.Message))
                .ForMember(dto => dto.SupportLevel, opt => opt.MapFrom(msg => msg.SupportLevel))
                .ForMember(dto => dto.UserId, opt => opt.MapFrom(msg => msg.UserId))
                .ForMember(dto => dto.Login, opt => opt.MapFrom(msg => msg.Login))
                .ForMember(dto => dto.Email, opt => opt.MapFrom(msg => msg.Email))
                .ForMember(dto => dto.Endpoint, opt => opt.MapFrom(msg => msg.Endpoint))
                .ForMember(dto => dto.AdditionalInfo, opt => opt.MapFrom(msg => msg.AdditionalInfo))
                .ForMember(dto => dto.Timestamp, opt => opt.MapFrom(msg => msg.AdditionDateTime));
        }
    }
}
