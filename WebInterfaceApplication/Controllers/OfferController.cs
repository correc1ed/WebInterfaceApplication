using Microsoft.AspNetCore.Mvc;
using WebInterfaceApplication.API.Controllers.Abstract;
using WebInterfaceApplication.Application.Features.Offers.Requests;
using WebInterfaceApplication.Application.Interfaces.Offers;

namespace WebInterfaceApplication.API.Controllers;

/// <summary>
/// Контроллер для Offer
/// </summary>
public class OfferController : BaseController
{
	private readonly IOfferService _offerService;

	public OfferController(IOfferService offerService)
	{
		_offerService = offerService;
	}

	/// <summary>
	/// Создание нового оффера
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpPost]
	public async Task<IActionResult> CreateOfferAsync(PostOfferRequest request)
	{
		var result = await _offerService.CreateOfferAsync(request);

		if (result.IsSuccess)
		{
			return Ok();
		}
		else
		{
			return BadRequest(result.ErrorMessage);
		}
	}

	/// <summary>
	/// Поиск офферов по тексту
	/// </summary>
	/// <param name="text"></param>
	/// <returns></returns>
	[HttpGet]
	public async Task<IActionResult> SearchOffersAsync(string text)
	{
		var result = await _offerService.SearchOffersAsync(text);

		if (result.IsSuccess)
		{
			return Ok(result.Data);
		}
		else
		{
			return BadRequest(result.ErrorMessage);
		}
	}
}
