using FluentValidation;

namespace FCADHACK
{
    public class UpdateDataSourceCommandValidator : AbstractValidator<UpdateDataSourceCommand>
    {
        public UpdateDataSourceCommandValidator()
        {
            RuleFor(x => x.Name).NotEqual(string.Empty).MaximumLength(150);
            RuleFor(x => x.Source).NotEqual(string.Empty);
            RuleFor(x => x.IsActive).NotNull();
        }
    }
}
