using FluentValidation;

namespace FCADHACK
{
    public class UpdateFiltrationRuleCommandValidator : AbstractValidator<UpdateFiltrationRuleCommand>
    {
        public UpdateFiltrationRuleCommandValidator()
        {
            RuleFor(x => x.Name).NotEqual(string.Empty).MaximumLength(150);
            RuleFor(x => x.RegularExpression).NotEqual(string.Empty).MaximumLength(500);
            RuleFor(x => x.FiltrationType).NotEqual(string.Empty).MaximumLength(100);
            RuleFor(x => x.IsActive).NotNull();
        }
    }
}
