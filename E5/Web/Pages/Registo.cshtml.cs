using GestaoDesportiva;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class RegistoModel(RepositorioDados repo) : PageModel
{
    public string Erro { get; private set; } = "";

    public void OnGet() { }

    public IActionResult OnPost(string nome, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) || (nome + email + password).Contains(';'))
        {
            Erro = "Dados inválidos.";
            return Page();
        }
        if (repo.Utilizadores.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
        {
            Erro = "Esse email já está registado.";
            return Page();
        }

        int id = repo.Utilizadores.Select(u => u.Identificacao).DefaultIfEmpty(0).Max() + 1;
        repo.Utilizadores.Add(new Utilizador(id, nome, email, password));
        repo.Guardar();
        return RedirectToPage("/Login");
    }
}
