using System;

namespace GestaoDesportiva
{
    public class Utilizador
    {
        // Atributos definidos no vosso diagrama
        public int Identificacao { get; private set; }
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public string Password { get; private set; }

        // Construtor: usado para criar um utilizador novo
        public Utilizador(int id, string nome, string email, string password)
        {
            Identificacao = id;
            Nome = nome;
            Email = email;
            Password = password;
        }

        // Métodos do diagrama (vazios por agora, é só o esqueleto)
        public void Registar()
        {
            Console.WriteLine("Utilizador registado com sucesso.");
        }

        public bool Login(string emailInserido, string passwordInserida)
        {
            // Verifica se o email e a password batem certo
            return (Email == emailInserido && Password == passwordInserida);
        }

        public void ConsultarPerfil()
        {
            Console.WriteLine($"Perfil: {Nome} | Email: {Email}");
        }
    }
}