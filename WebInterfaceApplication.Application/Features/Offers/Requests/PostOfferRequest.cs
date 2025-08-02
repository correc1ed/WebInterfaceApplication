namespace WebInterfaceApplication.Application.Features.Offers.Requests;

/// <summary>
/// Модель для добавления оффера
/// </summary>
public class PostOfferRequest
{
	/// <summary>
	/// Марка
	/// </summary>
	public string Brand { get; set; }

	/// <summary>
	/// Модель
	/// </summary>
	public string Model { get; set; }

	/// <summary>
	/// Id поставщика
	/// </summary>
	public int SupplierId { get; set; }
}
