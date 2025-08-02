using WebInterfaceApplication.Domain.Entities;

namespace WebInterfaceApplication.Domain.Interfaces.Repositories.Offers.Get;

/// <summary>
/// Интерфейс для операций чтения с репозитория Offer
/// </summary>
public interface IOfferReadableRepository
{
	/// <summary>
	/// Поиск офферов по тексту
	/// </summary>
	/// <param name="searchTerm"></param>
	/// <returns></returns>
	public Task<(IEnumerable<Offer> Offers, int TotalCount)> GetSearchOffersAsync(string searchTerm);
}
