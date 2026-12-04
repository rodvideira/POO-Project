namespace GestaoDesportiva
{
    // Exceção própria para erros nas regras das reservas
    public class ReservaException : Exception
    {
        public ReservaException(string mensagem) : base(mensagem) { }
    }

    // Regras de negócio das reservas
    public static class ServicoReservas
    {
        private static readonly object Trinco = new object();

        public static bool EstaAtiva(Reserva r) =>
            r.Estado == EstadoReserva.PENDENTE || r.Estado == EstadoReserva.CONFIRMADA;

        // Pendentes cuja hora de início passou expiram; confirmadas já terminadas ficam concluídas
        public static void AtualizarEstados(RepositorioDados repo)
        {
            lock (Trinco)
            {
                bool mudou = false;
                foreach (Reserva r in repo.Reservas)
                {
                    if (r.Estado == EstadoReserva.PENDENTE && r.Data.Date + r.HoraInicio <= DateTime.Now)
                    {
                        r.Estado = EstadoReserva.EXPIRADA;
                        mudou = true;
                    }
                    else if (r.Estado == EstadoReserva.CONFIRMADA && r.Data.Date + r.HoraFim <= DateTime.Now)
                    {
                        r.Estado = EstadoReserva.CONCLUIDA;
                        mudou = true;
                    }
                }
                if (mudou) repo.Guardar();
            }
        }

        public static void Criar(RepositorioDados repo, Utilizador cliente, int idEspaco,
            DateTime data, TimeSpan inicio, TimeSpan fim, Dictionary<int, int> pedido)
        {
            lock (Trinco)
            {
                Espaco espaco = Validar(repo, idEspaco, data, inicio, fim, null);
                var material = ValidarMaterial(espaco, pedido);
                int id = repo.Reservas.Select(r => r.Identificacao).DefaultIfEmpty(0).Max() + 1;
                repo.Reservas.Add(new Reserva(id, data.Date, inicio, fim, cliente, espaco) { Material = material });
                repo.Guardar();
            }
        }

        public static void Alterar(RepositorioDados repo, Reserva reserva, int idEspaco,
            DateTime data, TimeSpan inicio, TimeSpan fim, Dictionary<int, int> pedido)
        {
            lock (Trinco)
            {
                if (!EstaAtiva(reserva))
                    throw new ReservaException("Esta reserva já não pode ser alterada.");

                Espaco espaco = Validar(repo, idEspaco, data, inicio, fim, reserva);
                reserva.Material = ValidarMaterial(espaco, pedido);
                reserva.LocalReservado = espaco;
                reserva.TipoEspaco = espaco;
                reserva.Data = data.Date;
                reserva.HoraInicio = inicio;
                reserva.HoraFim = fim;
                reserva.Estado = EstadoReserva.PENDENTE; // tem de voltar a ser confirmada
                repo.Guardar();
            }
        }

        public static void Cancelar(RepositorioDados repo, Reserva reserva)
        {
            lock (Trinco)
            {
                if (!EstaAtiva(reserva))
                    throw new ReservaException("Esta reserva já não pode ser cancelada.");
                reserva.Estado = EstadoReserva.CANCELADA;
                repo.Guardar();
            }
        }

        public static void Confirmar(RepositorioDados repo, Reserva reserva)
        {
            lock (Trinco)
            {
                if (reserva.Estado != EstadoReserva.PENDENTE)
                    throw new ReservaException("Só é possível confirmar reservas pendentes.");
                reserva.Estado = EstadoReserva.CONFIRMADA;
                repo.Guardar();
            }
        }

        // Só aceita material operacional do espaço escolhido e dentro da quantidade existente.
        // Como não há reservas sobrepostas no mesmo espaço, o limite é a quantidade do equipamento.
        private static Dictionary<int, int> ValidarMaterial(Espaco espaco, Dictionary<int, int> pedido)
        {
            var material = new Dictionary<int, int>();
            foreach (var (id, quantidade) in pedido)
            {
                if (quantidade == 0) continue;
                Equipamento eq = espaco.Equipamentos.FirstOrDefault(e => e.Identificacao == id)
                    ?? throw new ReservaException("Esse material não pertence ao espaço escolhido.");
                if (eq.Estado != "Operacional")
                    throw new ReservaException($"{eq.Nome} não está operacional.");
                if (quantidade < 0 || quantidade > eq.QuantidadeDisponivel)
                    throw new ReservaException($"Quantidade inválida de {eq.Nome} (máximo {eq.QuantidadeDisponivel}).");
                material[id] = quantidade;
            }
            return material;
        }

        private static Espaco Validar(RepositorioDados repo, int idEspaco, DateTime data,
            TimeSpan inicio, TimeSpan fim, Reserva? ignorar)
        {
            Espaco espaco = repo.Espacos.FirstOrDefault(e => e.Identificacao == idEspaco)
                ?? throw new ReservaException("Espaço inexistente.");

            if (espaco.Estado != EstadoEspaco.DISPONIVEL)
                throw new ReservaException("Esse espaço está indisponível.");
            if (inicio < TimeSpan.Zero || fim >= TimeSpan.FromDays(1) || fim <= inicio)
                throw new ReservaException("A hora de fim tem de ser depois da hora de início.");
            if (data.Date + inicio <= DateTime.Now)
                throw new ReservaException("Não é possível reservar no passado.");

            bool conflito = repo.Reservas.Any(r => r != ignorar && EstaAtiva(r) &&
                r.LocalReservado.Identificacao == idEspaco && r.Data.Date == data.Date &&
                inicio < r.HoraFim && fim > r.HoraInicio);
            if (conflito)
                throw new ReservaException("Já existe uma reserva para esse espaço nesse horário.");

            return espaco;
        }
    }
}
