using kt11_ado.Models;
using kt11_ado.Services;
using Microsoft.AspNetCore.Mvc;

namespace kt11_ado.Controllers;

public class LibsodiumController : Controller
{
    private readonly ILibsodiumCryptoService _crypto;

    public LibsodiumController(ILibsodiumCryptoService crypto)
    {
        _crypto = crypto;
    }

    public IActionResult Index()
    {
        return View(new CryptoPageViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(CryptoPageViewModel model, string operation)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            if (string.IsNullOrWhiteSpace(model.Text))
            {
                model.ErrorMessage = "Введите текст.";
                return View(model);
            }

            model.Result = operation switch
            {
                "encrypt" => _crypto.Encrypt(model.Text, model.Password),
                "decrypt" => _crypto.Decrypt(model.Text.Trim(), model.Password),
                _ => null
            };

            if (model.Result is null)
                model.ErrorMessage = "Неизвестная операция.";
        }
        catch (Exception ex)
        {
            model.ErrorMessage = ex.Message;
        }

        return View(model);
    }
}
