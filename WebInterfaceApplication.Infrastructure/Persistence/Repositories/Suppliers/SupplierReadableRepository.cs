using Microsoft.EntityFrameworkCore;
using WebInterfaceApplication.Domain.Entities;
using WebInterfaceApplication.Domain.Interfaces.Repositories.Suppliers.Get;
using WebInterfaceApplication.Infrastructure.DataAccess;

namespace WebInterfaceApplication.Infrastructure.Persistence.Repositories.Suppliers;

/// <summary>
/// Репозиторий для операций чтения с Supplier
/// </summary>
public class SupplierReadableRepository : ISupplierReadableRepository
{
	private readonly ApplicationDbContext _context;

	public SupplierReadableRepository(ApplicationDbContext context) => _context = context;

	/// <summary>
	/// Получение самых популярных Supplier
	/// </summary>
	/// <returns></returns>
	public async Task<IEnumerable<(string Name, int OfferCount)>> GetPopularSuppliersAsync()
	{
		var result = await _context.Offers
			.GroupBy(o => new { o.Supplier.Id, o.Supplier.Name })
			.Select(g => new
			{
				g.Key.Name,
				OfferCount = g.Count()
			})
			.OrderByDescending(x => x.OfferCount)
			.Take(3)
			.ToListAsync();

		return result.Select(x => (x.Name, x.OfferCount));
	}

	/// <summary>
	/// Получение Supplier по Id
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	public async Task<Supplier> GetSupplierByIdAsync(int id)
	{
		return await _context.Suppliers.FirstOrDefaultAsync(_ => _.Id == id);
	}
}
