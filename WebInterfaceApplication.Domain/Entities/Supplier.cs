namespace WebInterfaceApplication.Domain.Entities;

/// <summary>
/// Поставщик
/// </summary>
public class Supplier
{
	/// <summary>
	/// Идентификатор
	/// </summary>
	public int Id { get; set; }

	/// <summary>
	/// Наименование
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// Дата создания
	/// </summary>
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
