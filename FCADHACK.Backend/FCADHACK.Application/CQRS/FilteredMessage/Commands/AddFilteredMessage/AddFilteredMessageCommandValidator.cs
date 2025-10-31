using FluentValidation;

namespace FCADHACK
{
    public class AddFilteredMessageCommandValidator : AbstractValidator<AddFilteredMessageCommand>
    {
        public AddFilteredMessageCommandValidator()
        {
            RuleFor(x => x.Message).NotEqual(string.Empty);
            RuleFor(x => x.SupportLevel).NotEqual(string.Empty).MaximumLength(100);
            RuleFor(x => x.Email).NotEqual(string.Empty).MaximumLength(1000).EmailAddress();
            RuleFor(x => x.Login).NotEqual(string.Empty).MaximumLength(1000);
            RuleFor(x => x.Endpoint).NotEqual(string.Empty);
            RuleFor(x => x.UserId).NotNull();
            RuleFor(x => x.AdditionDateTime).NotNull();
        }
    }
}
