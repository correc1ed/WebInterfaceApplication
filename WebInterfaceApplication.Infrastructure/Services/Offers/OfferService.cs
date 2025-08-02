using WebInterfaceApplication.Application.Features.Common;
using WebInterfaceApplication.Application.Features.Offers.Requests;
using WebInterfaceApplication.Application.Features.Offers.Responses;
using WebInterfaceApplication.Application.Interfaces.Offers;
using WebInterfaceApplication.Domain.Entities;
using WebInterfaceApplication.Domain.Interfaces.Repositories.Offers.Get;
using WebInterfaceApplication.Domain.Interfaces.Repositories.Offers.Post;
using WebInterfaceApplication.Domain.Interfaces.Repositories.Suppliers.Get;

namespace WebInterfaceApplication.Infrastructure.Services.Offers;

/// <summary>
/// Сервис для Offer
/// </summary>
public class OfferService : IOfferService
{
	private readonly IOfferReadableRepository _offerGetRepository;
	private readonly IOfferWritableRepository _offerPostRepository;

	private readonly ISupplierReadableRepository _supplierGetRepository;

	public OfferService(IOfferReadableRepository offerGetRepository,
		IOfferWritableRepository offerPostRepository,
		ISupplierReadableRepository supplierGetRepository)
	{
		_offerGetRepository = offerGetRepository;
		_offerPostRepository = offerPostRepository;
		_supplierGetRepository = supplierGetRepository;
	}

	/// <summary>
	/// Поиск сущностей Offer по тексту
	/// </summary>
	/// <param name="text"></param>
	/// <returns></returns>
	public async Task<ExecutionResult<GetSearchOffersResponse>> SearchOffersAsync(string text)
	{
		try
		{
			var offers = await _offerGetRepository.GetSearchOffersAsync(text);

			var data = new GetSearchOffersResponse()
			{
				Offers = offers.Offers,
				TotalCount = offers.TotalCount
			};

			return new ExecutionResult<GetSearchOffersResponse>()
			{
				IsSuccess = true,
				Data = data
			};
		}
		catch (Exception ex)
		{
			return new ExecutionResult<GetSearchOffersResponse>()
			{
				IsSuccess = false,
				ErrorMessage = ex.Message
			};
		}
	}

	/// <summary>
	/// Добавление новой сущности Offer
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	public async Task<ExecutionResult> CreateOfferAsync(PostOfferRequest request)
	{
		try
		{
			var supplier = await _supplierGetRepository.GetSupplierByIdAsync(request.SupplierId);

			if (supplier == null)
			{
				return new ExecutionResult<GetSearchOffersResponse>()
				{
					IsSuccess = false,
					ErrorMessage = "Supplier not found by SupplierId"
				};
			}

			var offer = new Offer()
			{
				Brand = request.Brand,
				Model = request.Model,
				SupplierId = request.SupplierId,
				Supplier = supplier,
				RegistrationDate = DateTime.Now
			};
			await _offerPostRepository.PostCreateOfferAsync(offer);

			return new ExecutionResult()
			{
				IsSuccess = true
			};
		}
		catch (Exception ex)
		{
			return new ExecutionResult<GetSearchOffersResponse>()
			{
				IsSuccess = false,
				ErrorMessage = ex.Message
			};
		}
	}
}
