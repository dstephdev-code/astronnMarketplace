using FluentValidation;

namespace Marketplace.Api.Endpoints.Customers.Requests.Validation
{
    public sealed class CreateCustomerValidator : AbstractValidator<CreateCustomerRequest>
    {
        public CreateCustomerValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty()
                .MaximumLength(128);
        }
    }
}
