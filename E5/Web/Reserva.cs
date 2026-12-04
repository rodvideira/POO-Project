using System;
using System.Collections.Generic;

namespace GestaoDesportiva
{
    public class Reserva
    {
        public int Identificacao { get; set; }
        public DateTime Data { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFim { get; set; }
        public EstadoReserva Estado { get; set; }
        public Utilizador TipoUtilizador { get; set; }
        public Espaco TipoEspaco { get; set; }

        public Utilizador Cliente { get; set; }
        public Espaco LocalReservado { get; set; }

        // Material pedido: id do equipamento -> quantidade
        public Dictionary<int, int> Material { get; set; } = new Dictionary<int, int>();

        public Reserva(int id, DateTime data, TimeSpan inicio, TimeSpan fim, Utilizador cliente, Espaco local)
        {
            Identificacao = id;
            Data = data;
            HoraInicio = inicio;
            HoraFim = fim;
            Estado = EstadoReserva.PENDENTE;
            Cliente = cliente;
            LocalReservado = local;
            TipoUtilizador = cliente;
            TipoEspaco = local;
        }
    }
}
