using WebInterfaceApplication.Application.Features.Common;
using WebInterfaceApplication.Application.Features.Suppliers.Responses;
using WebInterfaceApplication.Application.Interfaces.Suppliers;
using WebInterfaceApplication.Domain.Interfaces.Repositories.Suppliers.Get;

namespace WebInterfaceApplication.Infrastructure.Services.Suppliers;

/// <summary>
/// Сервис для Supplier
/// </summary>
public class SupplierService : ISupplierService
{
	private readonly ISupplierReadableRepository _supplierGetRepository;

	public SupplierService(ISupplierReadableRepository supplierGetRepository)
	{
		_supplierGetRepository = supplierGetRepository;
	}

	/// <summary>
	/// Вывод 3-ёх самых популярных сущностей Supplier
	/// </summary>
	/// <returns></returns>
	public async Task<ExecutionResult<IEnumerable<GetPopularSuppliersResponse>>> GetPopularSuppliersAsync()
	{
		var suppliers = await _supplierGetRepository.GetPopularSuppliersAsync();

		if (suppliers == null)
		{
			return new ExecutionResult<IEnumerable<GetPopularSuppliersResponse>>
			{
				IsSuccess = false,
				ErrorMessage = "Supplier list is null"
			};
		}

		var data = new List<GetPopularSuppliersResponse>();

		foreach (var supplier in suppliers)
		{
			data.Add(
				new GetPopularSuppliersResponse()
				{
					OfferCount = supplier.OfferCount,
					Name = supplier.Name
				}
				);
		}

		return new ExecutionResult<IEnumerable<GetPopularSuppliersResponse>>
		{
			IsSuccess = true,
			Data = data
		};
	}
}
