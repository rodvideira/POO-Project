using System;

namespace GestaoDesportiva
{
    public class Reserva
    {
        // Atributos do diagrama[cite: 37]
        public int Identificacao { get; set; }
        public DateTime Data { get; set; }
        public TimeSpan HoraInicio { get; set; } 
        public TimeSpan HoraFim { get; set; }
        public EstadoReserva Estado { get; set; }
        public utilizador TipoUtilizador { get; set; } // Associaçao com o tipo de utilizador (Gestor ou Cliente)
        public Espaco TipoEspaco { get; set; } // Associaçao com o tipo de espaço (Pavilhão, Campo, Sala, etc.)

        // Ligações vitais do diagrama (quem faz e onde é)[cite: 37]
        public Utilizador Cliente { get; set; }
        public Espaco LocalReservado { get; set; }

        public Reserva(int id, DateTime data, TimeSpan inicio, TimeSpan fim, Utilizador cliente, Espaco local)
        {
            Identificacao = id;
            Data = data;
            HoraInicio = inicio;
            HoraFim = fim;
            Estado = EstadoReserva.PENDENTE; // Começa sempre pendente[cite: 37]
            Cliente = cliente;
            LocalReservado = local;
        }
    }
}