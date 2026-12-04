using System.Security.Claims;
using GestaoDesportiva;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[Authorize]
public class PerfilModel(RepositorioDados repo) : PageModel
{
    public string Erro { get; private set; } = "";
    public string Mensagem { get; private set; } = "";
    public int IdUtilizador { get; private set; }
    public string TipoConta { get; private set; } = "";
    public string Nome { get; private set; } = "";
    public string Email { get; private set; } = "";

    private Utilizador? Atual() => repo.Utilizadores.FirstOrDefault(u =>
        u.Identificacao.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier));

    public IActionResult OnGet()
    {
        Utilizador? u = Atual();
        if (u == null) return NotFound();
        Mostrar(u);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? nome, string? email, string? novaPassword, string? passwordAtual)
    {
        Utilizador? u = Atual();
        if (u == null) return NotFound();

        if (passwordAtual == null || !u.Login(u.Email, passwordAtual))
            Erro = "Password atual incorreta.";
        else if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email) ||
                 (nome + email + novaPassword).Contains(';'))
            Erro = "Dados inválidos.";
        else if (repo.Utilizadores.Any(o => o != u && o.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            Erro = "Esse email já está registado.";
        else
        {
            u.AtualizarPerfil(nome.Trim(), email.Trim(), novaPassword);
            repo.Guardar();

            // Renova a sessão para o menu mostrar o nome novo
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, u.Identificacao.ToString()),
                new(ClaimTypes.Name, u.Nome),
                new(ClaimTypes.Role, u is Gestor ? "Gestor" : "Cliente")
            };
            var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(new ClaimsPrincipal(identidade));
            return RedirectToPage(new { ok = true });
        }

        Mostrar(u);
        return Page();
    }

    private void Mostrar(Utilizador u)
    {
        IdUtilizador = u.Identificacao;
        TipoConta = u is Gestor ? "Gestor" : "Cliente";
        Nome = u.Nome;
        Email = u.Email;
        if (Request.Query.ContainsKey("ok")) Mensagem = "Perfil atualizado.";
    }
}
