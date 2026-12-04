using GestaoDesportiva;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[Authorize(Roles = "Gestor")]
public class RelatoriosModel(RepositorioDados repo) : PageModel
{
    [BindProperty(SupportsGet = true)] public DateTime? De { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? Ate { get; set; }

    public string Erro { get; private set; } = "";
    public int TotalGeral => repo.Reservas.Count;
    public List<Reserva> NoPeriodo { get; private set; } = new();
    public List<LinhaEspaco> Linhas { get; private set; } = new();

    public void OnGet()
    {
        ServicoReservas.AtualizarEstados(repo);

        // Sem datas escolhidas, usa o intervalo de todas as reservas
        De ??= repo.Reservas.Count > 0 ? repo.Reservas.Min(r => r.Data) : DateTime.Today;
        Ate ??= repo.Reservas.Count > 0 ? repo.Reservas.Max(r => r.Data) : DateTime.Today;

        if (!ModelState.IsValid || Ate < De)
        {
            Erro = "Período inválido.";
            return;
        }
        NoPeriodo = ServicoRelatorios.NoPeriodo(repo, De.Value, Ate.Value);
        Linhas = ServicoRelatorios.PorEspaco(repo, De.Value, Ate.Value);
    }
}
