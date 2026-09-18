using Marketplace.Domain.Enities;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Application.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<Customer> Customers { get; }

        public Task<int> SaveChangesAsync(CancellationToken ct);
    }
}
