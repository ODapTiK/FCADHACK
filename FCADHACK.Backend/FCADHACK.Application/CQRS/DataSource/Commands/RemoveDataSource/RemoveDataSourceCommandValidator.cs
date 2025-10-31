using FluentValidation;

namespace FCADHACK
{
    public class RemoveDataSourceCommandValidator : AbstractValidator<RemoveDataSourceCommand>
    {
        public RemoveDataSourceCommandValidator()
        {
            RuleFor(x => x.Name).NotEqual(string.Empty).MaximumLength(150);
        }
    }
}
