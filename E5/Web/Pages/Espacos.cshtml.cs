using GestaoDesportiva;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class EspacosModel(RepositorioDados repo) : PageModel
{
    public List<Espaco> Espacos => repo.Espacos;
}
