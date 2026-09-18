using Marketplace.Application.Interfaces;
using Marketplace.Domain.Enities;

namespace Marketplace.Application.Features.Customers.Create
{
    public sealed class CreateCustomerHandler(IAppDbContext ctx)
    {
        public async Task<Guid> Handle(CreateCustomerCommand command, CancellationToken ct)
        {
            var customer = Customer.Create(command.Username);

            ctx.Customers.Add(customer);
            await ctx.SaveChangesAsync(ct);
            
            return customer.Id;
        }
    }
}
