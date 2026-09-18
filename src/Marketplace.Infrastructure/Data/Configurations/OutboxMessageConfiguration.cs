using Marketplace.Infrastructure.Messaging.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Marketplace.Infrastructure.Data.Configurations
{
    public sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
    {
        public void Configure(EntityTypeBuilder<OutboxMessage> builder)
        {
            builder.ToTable("outbox_messages");
            builder.HasKey(om => om.Id);

            builder.Property(om => om.Id)
                .ValueGeneratedNever();

            builder.Property(om => om.Type)
                .IsRequired()
                .HasMaxLength(512);

            builder.Property(om => om.Payload)
                .IsRequired()
                .HasColumnType("jsonb");

            builder.Property(om => om.CreatedAt)
                .IsRequired();

            builder.Property(om => om.Error)
                .HasMaxLength(4096);

            builder.HasIndex(om => new
            {
                om.ProcessedAt,
                om.CreatedAt
            });
        }
    }
}
