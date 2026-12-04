using System.Security.Claims;
using GestaoDesportiva;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[Authorize]
public class ReservaFormModel(RepositorioDados repo) : PageModel
{
    [BindProperty(SupportsGet = true)] public int? Id { get; set; }
    [BindProperty] public int IdEspaco { get; set; }
    [BindProperty] public DateTime? Data { get; set; }
    [BindProperty] public TimeSpan? Inicio { get; set; }
    [BindProperty] public TimeSpan? Fim { get; set; }
    [BindProperty] public Dictionary<int, int?> Qtd { get; set; } = new();

    public string Erro { get; private set; } = "";
    public List<Espaco> Espacos => repo.Espacos.Where(e => e.Estado == EstadoEspaco.DISPONIVEL).ToList();

    public IActionResult OnGet()
    {
        if (Id == null) return Page();

        Reserva? r = Procurar();
        if (r == null) return NotFound();
        IdEspaco = r.LocalReservado.Identificacao;
        Data = r.Data;
        Inicio = r.HoraInicio;
        Fim = r.HoraFim;
        Qtd = r.Material.ToDictionary(m => m.Key, m => (int?)m.Value);
        return Page();
    }

    public IActionResult OnPost()
    {
        ServicoReservas.AtualizarEstados(repo);
        try
        {
            if (!ModelState.IsValid || Data == null || Inicio == null || Fim == null)
                throw new ReservaException("Dados inválidos.");

            var pedido = Qtd.ToDictionary(q => q.Key, q => q.Value ?? 0);

            if (Id == null)
            {
                string? meuId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                Utilizador cliente = repo.Utilizadores.FirstOrDefault(u => u.Identificacao.ToString() == meuId)
                    ?? throw new ReservaException("Utilizador inexistente. Volte a iniciar sessão.");
                ServicoReservas.Criar(repo, cliente, IdEspaco, Data.Value, Inicio.Value, Fim.Value, pedido);
            }
            else
            {
                Reserva reserva = Procurar() ?? throw new ReservaException("Reserva inexistente.");
                ServicoReservas.Alterar(repo, reserva, IdEspaco, Data.Value, Inicio.Value, Fim.Value, pedido);
            }
            return RedirectToPage("/Reservas");
        }
        catch (ReservaException ex)
        {
            Erro = ex.Message;
            return Page();
        }
    }

    // Só devolve a reserva ao próprio cliente ou ao gestor
    private Reserva? Procurar()
    {
        string? meuId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return repo.Reservas.FirstOrDefault(r => r.Identificacao == Id &&
            (User.IsInRole("Gestor") || r.Cliente.Identificacao.ToString() == meuId));
    }
}
