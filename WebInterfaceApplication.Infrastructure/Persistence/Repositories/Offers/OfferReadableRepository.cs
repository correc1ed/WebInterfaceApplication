using Microsoft.EntityFrameworkCore;
using WebInterfaceApplication.Domain.Entities;
using WebInterfaceApplication.Domain.Interfaces.Repositories.Offers.Get;
using WebInterfaceApplication.Infrastructure.DataAccess;

namespace WebInterfaceApplication.Infrastructure.Persistence.Repositories.Offers;

/// <summary>
/// Репозиторий для операций чтения Offer
/// </summary>
public class OfferReadableRepository : IOfferReadableRepository
{
	private readonly ApplicationDbContext _context;

	public OfferReadableRepository(ApplicationDbContext context) => _context = context;

	/// <summary>
	/// Поиск офферов по тексту
	/// </summary>
	/// <param name="searchTerm"></param>
	/// <returns></returns>
	public async Task<(IEnumerable<Offer> Offers, int TotalCount)> GetSearchOffersAsync(string searchTerm)
	{
		var query = _context.Offers.Include(o => o.Supplier).AsQueryable();

		if (!string.IsNullOrWhiteSpace(searchTerm))
		{
			query = query.Where(o =>
				o.Brand.Contains(searchTerm) ||
				o.Model.Contains(searchTerm) ||
				o.Supplier.Name.Contains(searchTerm));
		}

		var totalCount = await query.CountAsync();
		var offers = await query.ToListAsync();

		return (offers, totalCount);
	}
}
