using Marketplace.Api.Endpoints.Customers.Requests;
using Marketplace.Api.Endpoints.Customers.Requests.Validation;
using Marketplace.Application.Features.Customers.Create;

namespace Marketplace.Api.Endpoints.Customers
{
    public static class CustomersEndpoints
    {
        public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapPost("/customers", CreateCustomer);

            return endpoints;
        }

        private static async Task<IResult> CreateCustomer(CreateCustomerRequest request, CreateCustomerValidator validator, CreateCustomerHandler handler, CancellationToken ct)
        {
            var validationResult = validator.Validate(request);
            if (!validationResult.IsValid) return Results.BadRequest();

            var command = new CreateCustomerCommand(request.Username);
            var customerId = await handler.Handle(command, ct);

            return Results.Created();
        }
    }
}
