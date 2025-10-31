using FluentValidation;

namespace FCADHACK
{
    public class RemoveFiltrationRuleCommandValidator : AbstractValidator<RemoveFiltrationRuleCommand>
    {
        public RemoveFiltrationRuleCommandValidator()
        {
            RuleFor(x => x.Name).NotEqual(string.Empty).MaximumLength(150);
        }
    }
}
