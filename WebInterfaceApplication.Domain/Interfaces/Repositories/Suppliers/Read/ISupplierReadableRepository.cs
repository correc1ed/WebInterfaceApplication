using WebInterfaceApplication.Domain.Entities;

namespace WebInterfaceApplication.Domain.Interfaces.Repositories.Suppliers.Get;

/// <summary>
/// Интерфейс для операций чтения с репозитория Supplier
/// </summary>
public interface ISupplierReadableRepository
{
	/// <summary>
	/// Получение самых популярных Supplier
	/// </summary>
	/// <returns></returns>
	public Task<IEnumerable<(string Name, int OfferCount)>> GetPopularSuppliersAsync();

	/// <summary>
	/// Получение Supplier по Id
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	public Task<Supplier> GetSupplierByIdAsync(int id);
}
