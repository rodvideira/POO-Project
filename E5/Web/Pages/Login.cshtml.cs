using System.Security.Claims;
using GestaoDesportiva;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class LoginModel(RepositorioDados repo) : PageModel
{
    public string Erro { get; private set; } = "";

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(string email, string password)
    {
        var u = repo.Utilizadores.FirstOrDefault(x => x.Login(email, password));
        if (u == null)
        {
            Erro = "Email ou password incorretos.";
            return Page();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, u.Identificacao.ToString()),
            new(ClaimTypes.Name, u.Nome),
            new(ClaimTypes.Role, u is Gestor ? "Gestor" : "Cliente")
        };
        var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identidade));
        return RedirectToPage("/Espacos");
    }
}
