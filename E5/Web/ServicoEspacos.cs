namespace GestaoDesportiva
{
    // Exceção própria para erros na gestão de espaços
    public class EspacoException : Exception
    {
        public EspacoException(string mensagem) : base(mensagem) { }
    }

    // Regras de negócio dos espaços desportivos
    public static class ServicoEspacos
    {
        public static void Guardar(RepositorioDados repo, int? id, string? nome, string? tipo,
            string? local, int capacidade, EstadoEspaco estado)
        {
            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(tipo) ||
                string.IsNullOrWhiteSpace(local))
                throw new EspacoException("Preencha todos os campos.");
            if ((nome + tipo + local).IndexOfAny(new[] { ';', '\r', '\n' }) >= 0)
                throw new EspacoException("Os campos não podem conter ';' nem mudanças de linha.");
            if (capacidade <= 0)
                throw new EspacoException("A capacidade tem de ser maior que zero.");
            if (!Enum.IsDefined(estado))
                throw new EspacoException("Estado inválido.");

            if (id == null)
            {
                int novoId = repo.Espacos.Select(e => e.Identificacao).DefaultIfEmpty(0).Max() + 1;
                Espaco novo = new Espaco(novoId, nome.Trim(), tipo.Trim(), local.Trim(), capacidade);
                novo.Estado = estado;
                repo.Espacos.Add(novo);
            }
            else
            {
                Espaco espaco = Procurar(repo, id.Value);
                espaco.Nome = nome.Trim();
                espaco.TipoEspaco = tipo.Trim();
                espaco.Localizacao = local.Trim();
                espaco.CapacidadeMaxima = capacidade;
                espaco.Estado = estado;
            }
            repo.Guardar();
        }

        public static void Remover(RepositorioDados repo, int id)
        {
            Espaco espaco = Procurar(repo, id);
            // Remover um espaço com reservas faria perder o histórico
            if (repo.Reservas.Any(r => r.LocalReservado.Identificacao == id))
                throw new EspacoException("Este espaço tem reservas. Altere o estado para indisponível.");
            repo.Espacos.Remove(espaco);
            repo.Guardar();
        }

        public static Espaco Procurar(RepositorioDados repo, int id) =>
            repo.Espacos.FirstOrDefault(e => e.Identificacao == id)
                ?? throw new EspacoException("Espaço inexistente.");
    }
}
