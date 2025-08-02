namespace WebInterfaceApplication.Domain.Entities;

/// <summary>
/// Оффер
/// </summary>
public class Offer
{
	/// <summary>
	/// Идентификатор
	/// </summary>
	public int Id { get; set; }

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

	/// <summary>
	/// Поставщик
	/// </summary>
	public Supplier Supplier { get; set; }

	/// <summary>
	/// Дата регистрации
	/// </summary>
	public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
}
