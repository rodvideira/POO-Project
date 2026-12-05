using System.Security.Cryptography;

namespace GestaoDesportiva
{
    // Guarda as passwords como hash PBKDF2 com um "sal" aleatório
    public static class Passwords
    {
        private const string Prefixo = "PBKDF2";
        private const int Iteracoes = 100_000;

        public static bool EstaProtegida(string valor) => valor.StartsWith(Prefixo + "$");

        public static string Gerar(string password)
        {
            byte[] sal = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Derivar(password, sal);
            return $"{Prefixo}${Convert.ToBase64String(sal)}${Convert.ToBase64String(hash)}";
        }

        public static bool Verificar(string password, string guardada)
        {
            string[] partes = guardada.Split('$');
            if (partes.Length != 3) return false;
            try
            {
                byte[] sal = Convert.FromBase64String(partes[1]);
                byte[] esperado = Convert.FromBase64String(partes[2]);
                return CryptographicOperations.FixedTimeEquals(Derivar(password, sal), esperado);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] Derivar(string password, byte[] sal) =>
            Rfc2898DeriveBytes.Pbkdf2(password, sal, Iteracoes, HashAlgorithmName.SHA256, 32);
    }
}
