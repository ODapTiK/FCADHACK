using FluentValidation;

namespace FCADHACK
{
    public class AdminAuthentificationQueryValidator : AbstractValidator<AdminAuthentificationQuery>
    {
        public AdminAuthentificationQueryValidator()
        {
            RuleFor(x => x.Login).NotEqual(string.Empty);
            RuleFor(x => x.Password).NotEqual(string.Empty);
        }
    }
}
