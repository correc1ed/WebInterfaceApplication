using Microsoft.EntityFrameworkCore;
using WebInterfaceApplication.Application.Interfaces.Offers;
using WebInterfaceApplication.Application.Interfaces.Suppliers;
using WebInterfaceApplication.Domain.Interfaces.Repositories.Offers.Get;
using WebInterfaceApplication.Domain.Interfaces.Repositories.Offers.Post;
using WebInterfaceApplication.Domain.Interfaces.Repositories.Suppliers.Get;
using WebInterfaceApplication.Infrastructure.DataAccess;
using WebInterfaceApplication.Infrastructure.Persistence.Repositories.Offers;
using WebInterfaceApplication.Infrastructure.Persistence.Repositories.Suppliers;
using WebInterfaceApplication.Infrastructure.Services.Offers;
using WebInterfaceApplication.Infrastructure.Services.Suppliers;

namespace WebInterfaceApplication.API.Extensions;

public static class ServiceExtensions
{
	public static void AddDatabaseContext(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContext<ApplicationDbContext>(options =>
			options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
	}
	public static IServiceCollection AddServicesAndRepositories(this IServiceCollection services)
	{
		services.AddScoped<IOfferService, OfferService>();
		services.AddScoped<ISupplierService, SupplierService>();

		services.AddScoped<IOfferReadableRepository, OfferReadableRepository>();
		services.AddScoped<IOfferWritableRepository, OfferWritableRepository>();
		services.AddScoped<ISupplierReadableRepository, SupplierReadableRepository>();

		return services;
	}
}
