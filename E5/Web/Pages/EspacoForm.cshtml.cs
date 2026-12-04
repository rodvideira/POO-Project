using GestaoDesportiva;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[Authorize(Roles = "Gestor")]
public class EspacoFormModel(RepositorioDados repo) : PageModel
{
    [BindProperty(SupportsGet = true)] public int? Id { get; set; }
    [BindProperty] public string? Nome { get; set; }
    [BindProperty] public string? Tipo { get; set; }
    [BindProperty] public string? Local { get; set; }
    [BindProperty] public int Capacidade { get; set; } = 1;
    [BindProperty] public EstadoEspaco Estado { get; set; }

    public string Erro { get; private set; } = "";

    public IActionResult OnGet()
    {
        if (Id == null) return Page();

        Espaco? e = repo.Espacos.FirstOrDefault(x => x.Identificacao == Id);
        if (e == null) return NotFound();
        Nome = e.Nome;
        Tipo = e.TipoEspaco;
        Local = e.Localizacao;
        Capacidade = e.CapacidadeMaxima;
        Estado = e.Estado;
        return Page();
    }

    public IActionResult OnPost()
    {
        try
        {
            if (!ModelState.IsValid) throw new EspacoException("Dados inválidos.");
            ServicoEspacos.Guardar(repo, Id, Nome, Tipo, Local, Capacidade, Estado);
            return RedirectToPage("/Espacos");
        }
        catch (EspacoException ex)
        {
            Erro = ex.Message;
            return Page();
        }
    }
}
