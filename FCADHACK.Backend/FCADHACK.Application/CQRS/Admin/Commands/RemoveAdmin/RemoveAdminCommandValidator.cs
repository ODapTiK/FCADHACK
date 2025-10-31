using FluentValidation;

namespace FCADHACK
{
    public class RemoveAdminCommandValidator : AbstractValidator<RemoveAdminCommand>
    {
        public RemoveAdminCommandValidator()
        {
            RuleFor(x => x.Login).NotEqual(string.Empty);
        }
    }
}
