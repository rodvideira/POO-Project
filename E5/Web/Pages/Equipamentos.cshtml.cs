using GestaoDesportiva;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[Authorize(Roles = "Gestor")]
public class EquipamentosModel(RepositorioDados repo) : PageModel
{
    public string Erro { get; private set; } = "";
    public List<Equipamento> Lista => repo.Equipamentos;

    public string NomeEspaco(Equipamento q) =>
        repo.Espacos.FirstOrDefault(e => e.Equipamentos.Contains(q))?.Nome ?? "-";

    public void OnGet() { }

    public IActionResult OnPostRemover(int id)
    {
        try
        {
            ServicoEquipamentos.Remover(repo, id);
            return RedirectToPage();
        }
        catch (EquipamentoException ex)
        {
            Erro = ex.Message;
            return Page();
        }
    }
}
