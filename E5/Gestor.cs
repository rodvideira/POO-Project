using System;

namespace GestaoDesportiva
{
    // O ": Utilizador" significa que o Gestor é um Utilizador especial[cite: 37]
    public class Gestor : Utilizador
    {
        // O "base" envia os dados para a classe Utilizador
        public Gestor(int id, string nome, string email, string password) 
            : base(id, nome, email, password)
        {
        }

        // Poderes exclusivos do Gestor[cite: 37]
        public void AdicionarEspaco()
        {
            Console.WriteLine("Espaço adicionado.");
        }

        public void AlterarEspaco()
        {
            Console.WriteLine("Espaço alterado.");
        }

        public void GerirEquipamentos()
        {
            Console.WriteLine("Equipamentos atualizados.");
        }

        public void AlterarEstadoReserva()
        {
            Console.WriteLine("Estado da reserva alterado.");
        }

        public void VisualizarRelatorios()
        {
            Console.WriteLine("A mostrar relatórios e estatísticas...");
        }
    }
}