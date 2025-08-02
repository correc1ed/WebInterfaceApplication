using WebInterfaceApplication.Application.Features.Common;
using WebInterfaceApplication.Application.Features.Offers.Requests;
using WebInterfaceApplication.Application.Features.Offers.Responses;

namespace WebInterfaceApplication.Application.Interfaces.Offers;

/// <summary>
/// Сервис для Offer
/// </summary>
public interface IOfferService
{
	/// <summary>
	/// Добавление новой сущности Offer
	/// </summary>
	/// <param name="offer"></param>
	/// <returns></returns>
	public Task<ExecutionResult> CreateOfferAsync(PostOfferRequest offer);

	/// <summary>
	/// Поиск сущностей Offer по тексту
	/// </summary>
	/// <param name="text"></param>
	/// <returns></returns>
	public Task<ExecutionResult<GetSearchOffersResponse>> SearchOffersAsync(string text);
}
