using AutoMapper;
using TravelAgency;

namespace FCADHACK
{
    public class AddAdminDTO : IMapWith<AddAdminCommand>
    {
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public void Mapping(Profile profile)
        {
            profile.CreateMap<AddAdminDTO, AddAdminCommand>()
                .ForMember(query => query.Login, opt => opt.MapFrom(dto => dto.Login))
                .ForMember(query => query.Password, opt => opt.MapFrom(dto => dto.Password));
        }
    }
}
