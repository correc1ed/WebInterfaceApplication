using WebInterfaceApplication.Domain.Entities;

namespace WebInterfaceApplication.Application.Features.Offers.Responses;

/// <summary>
/// Модель для вывода результата поисков офферов
/// </summary>
public class GetSearchOffersResponse
{
	/// <summary>
	/// Список офферов
	/// </summary>
	public IEnumerable<Offer> Offers { get; set; }

	/// <summary>
	/// Количество
	/// </summary>
	public int TotalCount { get; set; }
}
