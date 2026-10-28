using System.Collections.Generic;

namespace GestaoDesportiva
{
    public class Espaco
    {
        // Atributos do diagrama[cite: 37]
        public int Identificacao { get; set; }
        public string Nome { get; set; }
        public string TipoEspaco { get; set; }
        public string Localizacao { get; set; }
        public int CapacidadeMaxima { get; set; }
        public EstadoEspaco Estado { get; set; }

        // Lista para guardar os equipamentos que este espaço possui[cite: 37]
        public List<Equipamento> Equipamentos { get; set; }

        public Espaco(int id, string nome, string tipo, string local, int capacidade)
        {
            Identificacao = id;
            Nome = nome;
            TipoEspaco = tipo;
            Localizacao = local;
            CapacidadeMaxima = capacidade;
            Estado = EstadoEspaco.DISPONIVEL; 
            
            // Inicia a lista vazia pronta a receber equipamentos
            Equipamentos = new List<Equipamento>();
        }
    }
}