using System.ComponentModel.DataAnnotations;

namespace ShopCompWeb.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Введите логин")]
    [Display(Name = "Логин")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите пароль")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

public class CategoryFormViewModel
{
    public int? Id { get; set; }

    [Required]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    public string? Description { get; set; }
}

public class SupplierFormViewModel
{
    public int? Id { get; set; }

    [Required]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Телефон")]
    public string Phone { get; set; } = string.Empty;

    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Display(Name = "Адрес")]
    public string? Address { get; set; }
}

public class ProductFormViewModel
{
    public int? Id { get; set; }

    [Required]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Display(Name = "SKU")]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Категория")]
    public int CategoryId { get; set; }

    [Required]
    [Display(Name = "Поставщик")]
    public int SupplierId { get; set; }

    [Required]
    [Display(Name = "Цена продажи")]
    public decimal SalePrice { get; set; }

    [Display(Name = "Порог низкого остатка")]
    public int LowStockThreshold { get; set; }

    [Display(Name = "Участвует в автосписании (демо)")]
    public bool ParticipateInAutoWriteOff { get; set; }
}

public class IncomeViewModel
{
    [Required]
    [Display(Name = "Товар")]
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    [Display(Name = "Количество")]
    public int Quantity { get; set; }

    [Display(Name = "Поставщик (для движения)")]
    public int? SupplierId { get; set; }
}

public class SaleCreateViewModel
{
    [Required]
    [Display(Name = "Товар")]
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    [Display(Name = "Количество")]
    public int Quantity { get; set; }

    [Range(0, 100)]
    [Display(Name = "Скидка, %")]
    public decimal DiscountPercent { get; set; }
}

public class StockMovementsViewModel
{
    [Required]
    [Display(Name = "С")]
    public DateOnly From { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required]
    [Display(Name = "По")]
    public DateOnly To { get; set; } = DateOnly.FromDateTime(DateTime.Today);
}

public class TurnoverReportViewModel
{
    [Required]
    [Display(Name = "С")]
    public DateOnly From { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddMonths(-1));

    [Required]
    [Display(Name = "По")]
    public DateOnly To { get; set; } = DateOnly.FromDateTime(DateTime.Today);
}

public class LowStockReportViewModel
{
    [Required]
    [Range(0, int.MaxValue)]
    [Display(Name = "Порог")]
    public int Threshold { get; set; } = 10;
}

public class WriteOffViewModel
{
    [Required]
    [Display(Name = "Товар")]
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    [Display(Name = "Количество")]
    public int Quantity { get; set; }

    [Required]
    [Display(Name = "Причина")]
    public string Reason { get; set; } = string.Empty;
}

public class ProductsIndexViewModel
{
    public IReadOnlyList<ShopCompWeb.Data.Entities.ProductEntity> Products { get; set; } = Array.Empty<ShopCompWeb.Data.Entities.ProductEntity>();
    public int? CategoryId { get; set; }
    public string? Search { get; set; }
}
