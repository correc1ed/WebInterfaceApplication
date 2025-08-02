using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebInterfaceApplication.Domain.Entities.Configurations;

public class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
	public void Configure(EntityTypeBuilder<Offer> builder)
	{
		builder.HasKey(o => o.Id);

		builder.Property(o => o.Brand)
			.IsRequired()
			.HasMaxLength(100);

		builder.Property(o => o.Model)
			.IsRequired()
			.HasMaxLength(100);

		builder.Property(o => o.RegistrationDate)
			.IsRequired();

		builder.HasOne(o => o.Supplier)
			.WithMany()
			.HasForeignKey(o => o.SupplierId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasData(
			new Offer
			{
				Id = 1,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 1,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 2,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 1,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 3,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 1,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 4,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 1,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 5,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 1,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 6,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 2,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 7,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 2,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 8,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 2,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 9,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 2,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 10,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 2,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 11,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 3,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 12,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 3,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 13,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 3,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 14,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 3,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			},
			new Offer
			{
				Id = 15,
				Brand = "TestBrand",
				Model = "TestModel",
				SupplierId = 3,
				RegistrationDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			}
		);
	}
}
