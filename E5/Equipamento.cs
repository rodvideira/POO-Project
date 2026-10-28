namespace GestaoDesportiva
{
    public class Equipamento
    {
        // Atributos do diagrama[cite: 37]
        public int Identificacao { get; set; }
        public string Nome { get; set; }
        public int QuantidadeDisponivel { get; set; }
        public string Estado { get; set; }

        public Equipamento(int id, string nome, int quantidade, string estado)
        {
            Identificacao = id;
            Nome = nome;
            QuantidadeDisponivel = quantidade;
            Estado = estado;
        }
    }
}