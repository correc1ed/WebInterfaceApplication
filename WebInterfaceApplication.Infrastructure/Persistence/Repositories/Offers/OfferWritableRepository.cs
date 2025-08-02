using WebInterfaceApplication.Domain.Entities;
using WebInterfaceApplication.Domain.Interfaces.Repositories.Offers.Post;
using WebInterfaceApplication.Infrastructure.DataAccess;

namespace WebInterfaceApplication.Infrastructure.Persistence.Repositories.Offers;

/// <summary>
/// Репозиторий для операций записи в Offer
/// </summary>
public class OfferWritableRepository : IOfferWritableRepository
{
	private readonly ApplicationDbContext _context;

	public OfferWritableRepository(ApplicationDbContext context) => _context = context;

	/// <summary>
	/// Создание нового экземпляра сущности Offer
	/// </summary>
	/// <param name="offer"></param>
	/// <returns></returns>
	public async Task PostCreateOfferAsync(Offer offer)
	{
		_context.Offers.Add(offer);

		await _context.SaveChangesAsync();
	}
}
