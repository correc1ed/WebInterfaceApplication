using WebInterfaceApplication.Domain.Entities;

namespace WebInterfaceApplication.Domain.Interfaces.Repositories.Offers.Post;

/// <summary>
/// Интерфейс для операций записи с репозитория Offer
/// </summary>
public interface IOfferWritableRepository
{
	/// <summary>
	/// Создание нового экземпляра сущности Offer
	/// </summary>
	/// <param name="offer"></param>
	/// <returns></returns>
	public Task PostCreateOfferAsync(Offer offer);
}
