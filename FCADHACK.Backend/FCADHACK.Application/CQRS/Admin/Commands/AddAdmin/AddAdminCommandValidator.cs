using FluentValidation;

namespace FCADHACK
{
    public class AddAdminCommandValidator : AbstractValidator<AddAdminCommand>
    {
        public AddAdminCommandValidator()
        {
            RuleFor(x => x.Login).NotEqual(string.Empty);
            RuleFor(x => x.Password).NotEqual(string.Empty);
        }
    }
}
