using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebInterfaceApplication.Domain.Entities.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
	public void Configure(EntityTypeBuilder<Supplier> builder)
	{
		builder.HasKey(s => s.Id);

		builder.Property(s => s.Name)
			.IsRequired()
			.HasMaxLength(255);

		builder.Property(s => s.CreatedAt)
			.IsRequired();

		builder.HasData(
			new Supplier
			{
				Id = 1,
				Name = "TestSupplier",
				CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Supplier
			{
				Id = 2,
				Name = "TestSupplier",
				CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Supplier
			{
				Id = 3,
				Name = "TestSupplier",
				CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Supplier
			{
				Id = 4,
				Name = "TestSupplier",
				CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Supplier
			{
				Id = 5,
				Name = "TestSupplier",
				CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			}
		);
	}
}
