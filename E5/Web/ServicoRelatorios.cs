namespace GestaoDesportiva
{
    // Linha do relatório referente a um espaço
    public record LinhaEspaco(string Nome, int Reservas, double Horas, double Ocupacao);

    public static class ServicoRelatorios
    {
        // Horário considerado para a taxa de ocupação: 08:00 às 23:00
        public static readonly TimeSpan Abertura = TimeSpan.FromHours(8);
        public static readonly TimeSpan Fecho = TimeSpan.FromHours(23);

        public static List<Reserva> NoPeriodo(RepositorioDados repo, DateTime de, DateTime ate) =>
            repo.Reservas.Where(r => r.Data.Date >= de.Date && r.Data.Date <= ate.Date).ToList();

        // Só contam como utilização as reservas confirmadas ou concluídas
        private static bool Utilizada(Reserva r) =>
            r.Estado == EstadoReserva.CONFIRMADA || r.Estado == EstadoReserva.CONCLUIDA;

        private static double HorasNoHorario(Reserva r)
        {
            TimeSpan inicio = r.HoraInicio > Abertura ? r.HoraInicio : Abertura;
            TimeSpan fim = r.HoraFim < Fecho ? r.HoraFim : Fecho;
            return fim > inicio ? (fim - inicio).TotalHours : 0;
        }

        // Ordenado dos espaços mais utilizados para os menos utilizados
        public static List<LinhaEspaco> PorEspaco(RepositorioDados repo, DateTime de, DateTime ate)
        {
            List<Reserva> reservas = NoPeriodo(repo, de, ate);
            double horasDisponiveis = ((ate.Date - de.Date).Days + 1) * (Fecho - Abertura).TotalHours;

            return repo.Espacos.Select(e =>
                {
                    var doEspaco = reservas.Where(r => r.LocalReservado.Identificacao == e.Identificacao).ToList();
                    double horas = doEspaco.Where(Utilizada).Sum(HorasNoHorario);
                    return new LinhaEspaco(e.Nome, doEspaco.Count, horas, 100 * horas / horasDisponiveis);
                })
                .OrderByDescending(l => l.Horas).ThenByDescending(l => l.Reservas)
                .ToList();
        }
    }
}
