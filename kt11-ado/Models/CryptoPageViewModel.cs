using System.ComponentModel.DataAnnotations;

namespace kt11_ado.Models;

public class CryptoPageViewModel
{
    [Display(Name = "Текст")]
    public string? Text { get; set; }

    [Display(Name = "Пароль / ключевая фраза")]
    [Required(ErrorMessage = "Укажите пароль.")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Результат")]
    public string? Result { get; set; }

    public string? ErrorMessage { get; set; }
}
