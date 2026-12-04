using System;
using System.Collections.Generic;

namespace GestaoDesportiva
{
    public class RepositorioDados
    {
        public List<Utilizador> Utilizadores { get; set; } = new List<Utilizador>();
        public List<Espaco> Espacos { get; set; } = new List<Espaco>();
        public List<Equipamento> Equipamentos { get; set; } = new List<Equipamento>();
        public List<Reserva> Reservas { get; set; } = new List<Reserva>();

        private GestorFicheiros gestorFicheiros = new GestorFicheiros();

        public void Carregar()
        {
            gestorFicheiros.CarregarTudo(Utilizadores, Espacos, Equipamentos, Reservas);

            if (Utilizadores.Count == 0)
            {
                Utilizadores.Add(new Gestor(1, "Administrador", "gestor@estgv.ipv.pt", "1234"));
                Utilizadores.Add(new Utilizador(2, "Sérgio Medina", "sergio@estgv.ipv.pt", "1234"));
            }

            if (Espacos.Count == 0)
            {
                Espacos.Add(new Espaco(1, "Pavilhão Gimnodesportivo", "Pavilhão", "Campus ESTGV", 100));
                Espacos.Add(new Espaco(2, "Campo Sintético", "Campo", "Zona Desportiva", 22));
                Espacos.Add(new Espaco(3, "Sala de Musculação", "Sala", "Bloco Desportivo", 15));
            }

            if (Equipamentos.Count == 0)
            {
                Equipamentos.Add(new Equipamento(1, "Bolas de Futsal", 10, "Operacional"));
                Equipamentos.Add(new Equipamento(2, "Coletes de Treino", 25, "Operacional"));
                Equipamentos.Add(new Equipamento(3, "Redes de Voleibol", 4, "Operacional"));
            }

            if (Reservas.Count == 0)
            {
                Reservas.Add(new Reserva(1, DateTime.Today.AddDays(1), new TimeSpan(14, 0, 0), new TimeSpan(16, 0, 0), Utilizadores[1], Espacos[0]));
            }

            Guardar();
        }

        public void Guardar()
        {
            gestorFicheiros.GuardarTudo(Utilizadores, Espacos, Equipamentos, Reservas);
        }
    }
}
