using Microsoft.AspNetCore.Mvc;
using WebInterfaceApplication.API.Controllers.Abstract;
using WebInterfaceApplication.Application.Interfaces.Suppliers;

namespace WebInterfaceApplication.API.Controllers;

/// <summary>
/// Контроллер для Supplier
/// </summary>
public class SupplierController : BaseController
{
	private readonly ISupplierService _supplierService;

	public SupplierController(ISupplierService supplierService)
	{
		_supplierService = supplierService;
	}

	/// <summary>
	/// Вывод популярных поставщиков
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	public async Task<IActionResult> GetPopularSuppliersAsync()
	{
		var result = await _supplierService.GetPopularSuppliersAsync();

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
