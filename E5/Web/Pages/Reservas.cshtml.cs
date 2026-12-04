using System.Security.Claims;
using GestaoDesportiva;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[Authorize]
public class ReservasModel(RepositorioDados repo) : PageModel
{
    public string Erro { get; private set; } = "";
    public List<Reserva> Lista { get; private set; } = new();

    public void OnGet() => Carregar();

    public string NomeMaterial(int id) =>
        repo.Equipamentos.FirstOrDefault(e => e.Identificacao == id)?.Nome ?? "?";

    public IActionResult OnPostCancelar(int id) =>
        Executar(id, r => ServicoReservas.Cancelar(repo, r));

    public IActionResult OnPostConfirmar(int id)
    {
        if (!User.IsInRole("Gestor")) return Forbid();
        return Executar(id, r => ServicoReservas.Confirmar(repo, r));
    }

    private IActionResult Executar(int id, Action<Reserva> acao)
    {
        ServicoReservas.AtualizarEstados(repo);
        try
        {
            Reserva reserva = Visiveis().FirstOrDefault(r => r.Identificacao == id)
                ?? throw new ReservaException("Reserva inexistente.");
            acao(reserva);
            return RedirectToPage();
        }
        catch (ReservaException ex)
        {
            Erro = ex.Message;
            Carregar();
            return Page();
        }
    }

    // O gestor vê todas as reservas; o cliente só as suas
    private IEnumerable<Reserva> Visiveis()
    {
        string? meuId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return repo.Reservas.Where(r => User.IsInRole("Gestor") || r.Cliente.Identificacao.ToString() == meuId);
    }

    private void Carregar()
    {
        ServicoReservas.AtualizarEstados(repo);
        Lista = Visiveis().OrderByDescending(r => r.Data).ThenBy(r => r.HoraInicio).ToList();
    }
}
