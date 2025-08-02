using WebInterfaceApplication.Application.Features.Common;
using WebInterfaceApplication.Application.Features.Suppliers.Responses;

namespace WebInterfaceApplication.Application.Interfaces.Suppliers;

/// <summary>
/// Сервис для Supplier
/// </summary>
public interface ISupplierService
{
	/// <summary>
	/// Вывод 3-ёх самых популярных сущностей Supplier
	/// </summary>
	/// <returns></returns>
	public Task<ExecutionResult<IEnumerable<GetPopularSuppliersResponse>>> GetPopularSuppliersAsync();
}
