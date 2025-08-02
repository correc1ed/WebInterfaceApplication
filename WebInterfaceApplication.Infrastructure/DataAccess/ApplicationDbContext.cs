using Microsoft.EntityFrameworkCore;
using System.Reflection;
using WebInterfaceApplication.Domain.Entities;
using WebInterfaceApplication.Domain.Entities.Configurations;

namespace WebInterfaceApplication.Infrastructure.DataAccess;

/// <summary>
/// Контекст базы данных для веб интерфейса
/// </summary>
public class ApplicationDbContext : DbContext
{
	/// <summary>
	/// Список офферов
	/// </summary>
	public DbSet<Offer> Offers { get; set; }

	/// <summary>
	/// Список поставщиков
	/// </summary>
	public DbSet<Supplier> Suppliers { get; set; }

	/// <summary>
	/// Конструктор для датаконтекста
	/// </summary>
	/// <param name="options"></param>
	public ApplicationDbContext(DbContextOptions options) : base(options)
	{ }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfiguration(new SupplierConfiguration());
		modelBuilder.ApplyConfiguration(new OfferConfiguration());
	}
}
