using GestaoDesportiva;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[Authorize(Roles = "Gestor")]
public class EquipamentoFormModel(RepositorioDados repo) : PageModel
{
    [BindProperty(SupportsGet = true)] public int? Id { get; set; }
    [BindProperty] public string? Nome { get; set; }
    [BindProperty] public int Quantidade { get; set; }
    [BindProperty] public string? Estado { get; set; }
    [BindProperty] public int IdEspaco { get; set; }

    public string Erro { get; private set; } = "";
    public List<Espaco> Espacos => repo.Espacos;

    public IActionResult OnGet()
    {
        if (Id == null) return Page();

        Equipamento? q = repo.Equipamentos.FirstOrDefault(x => x.Identificacao == Id);
        if (q == null) return NotFound();
        Nome = q.Nome;
        Quantidade = q.QuantidadeDisponivel;
        Estado = q.Estado;
        IdEspaco = repo.Espacos.FirstOrDefault(e => e.Equipamentos.Contains(q))?.Identificacao ?? 0;
        return Page();
    }

    public IActionResult OnPost()
    {
        try
        {
            if (!ModelState.IsValid) throw new EquipamentoException("Dados inválidos.");
            ServicoEquipamentos.Guardar(repo, Id, Nome, Quantidade, Estado, IdEspaco);
            return RedirectToPage("/Equipamentos");
        }
        catch (EquipamentoException ex)
        {
            Erro = ex.Message;
            return Page();
        }
    }
}
