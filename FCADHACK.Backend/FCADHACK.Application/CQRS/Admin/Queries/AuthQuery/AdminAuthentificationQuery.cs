using MediatR;

namespace FCADHACK
{
    public class AdminAuthentificationQuery : IRequest<string>
    {
        public string Login { get; set; } = string.Empty;
        public string Password {  get; set; } = string.Empty;
    }
}
