
namespace GestaoDesportiva
{
    public class Utilizador
    {
        public int Identificacao { get; private set; }
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public string Password { get; private set; }

        public Utilizador(int id, string nome, string email, string password)
        {
            Identificacao = id;
            Nome = nome;
            Email = email;
            // Passwords ainda em texto simples (ficheiros antigos) são convertidas em hash
            Password = Passwords.EstaProtegida(password) ? password : Passwords.Gerar(password);
        }

        public void Registar()
        {
            Console.WriteLine($"Utilizador '{Nome}' registado com sucesso (ID: {Identificacao}).");
        }

        // Altera os dados do perfil; a password só muda se for indicada uma nova
        public void AtualizarPerfil(string nome, string email, string? novaPassword)
        {
            Nome = nome;
            Email = email;
            if (!string.IsNullOrWhiteSpace(novaPassword)) Password = Passwords.Gerar(novaPassword);
        }

        public bool Login(string emailInserido, string passwordInserida)
        {
            return Email == emailInserido && Passwords.Verificar(passwordInserida, Password);
        }

        public void ConsultarPerfil()
        {
            string tipo = (this is Gestor) ? "Gestor" : "Cliente";
            Console.WriteLine("\n--- PERFIL DO UTILIZADOR ---");
            Console.WriteLine($"ID: {Identificacao}");
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Tipo de Conta: {tipo}");
        }
    }
}
