namespace GestaoDesportiva
{
    public class EquipamentoException : Exception
    {
        public EquipamentoException(string mensagem) : base(mensagem) { }
    }

    // Regras de negócio dos equipamentos
    public static class ServicoEquipamentos
    {
        public static readonly string[] Estados = { "Operacional", "Em Manutenção", "Avariado" };

        public static void Guardar(RepositorioDados repo, int? id, string? nome, int quantidade,
            string? estado, int idEspaco)
        {
            if (string.IsNullOrWhiteSpace(nome) || nome.IndexOfAny(new[] { ';', '\r', '\n' }) >= 0)
                throw new EquipamentoException("Nome inválido.");
            if (quantidade < 0)
                throw new EquipamentoException("A quantidade não pode ser negativa.");
            if (estado == null || !Estados.Contains(estado))
                throw new EquipamentoException("Estado inválido.");

            Espaco? espaco = repo.Espacos.FirstOrDefault(e => e.Identificacao == idEspaco);
            if (idEspaco != 0 && espaco == null)
                throw new EquipamentoException("Espaço inexistente.");

            Equipamento eq;
            if (id == null)
            {
                int novoId = repo.Equipamentos.Select(e => e.Identificacao).DefaultIfEmpty(0).Max() + 1;
                eq = new Equipamento(novoId, nome.Trim(), quantidade, estado);
                repo.Equipamentos.Add(eq);
            }
            else
            {
                eq = Procurar(repo, id.Value);
                eq.Nome = nome.Trim();
                eq.QuantidadeDisponivel = quantidade;
                eq.Estado = estado;
            }

            foreach (Espaco e in repo.Espacos) e.Equipamentos.Remove(eq);
            espaco?.Equipamentos.Add(eq);
            repo.Guardar();
        }

        public static void Remover(RepositorioDados repo, int id)
        {
            Equipamento eq = Procurar(repo, id);
            foreach (Espaco e in repo.Espacos) e.Equipamentos.Remove(eq);
            repo.Equipamentos.Remove(eq);
            foreach (Reserva r in repo.Reservas) r.Material.Remove(id);
            repo.Guardar();
        }

        public static Equipamento Procurar(RepositorioDados repo, int id) =>
            repo.Equipamentos.FirstOrDefault(e => e.Identificacao == id)
                ?? throw new EquipamentoException("Equipamento inexistente.");
    }
}
