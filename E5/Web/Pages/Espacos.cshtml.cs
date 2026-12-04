using GestaoDesportiva;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class EspacosModel(RepositorioDados repo) : PageModel
{
    public string Erro { get; private set; } = "";
    public List<Espaco> Espacos => repo.Espacos;

    public void OnGet() { }

    public IActionResult OnPostRemover(int id)
    {
        if (!User.IsInRole("Gestor")) return Forbid();
        try
        {
            ServicoEspacos.Remover(repo, id);
            return RedirectToPage();
        }
        catch (EspacoException ex)
        {
            Erro = ex.Message;
            return Page();
        }
    }
}
