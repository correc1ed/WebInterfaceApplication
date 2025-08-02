namespace WebInterfaceApplication.Application.Features.Suppliers.Responses;

/// <summary>
/// Модель для вывода популярных Supplier-ов
/// </summary>
public class GetPopularSuppliersResponse
{
	/// <summary>
	/// Название
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// Количество офферов
	/// </summary>
	public int OfferCount { get; set; }
}
