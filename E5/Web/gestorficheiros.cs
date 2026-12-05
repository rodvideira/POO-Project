using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace GestaoDesportiva
{
    public class GestorFicheiros
    {
        private string pastaDados = "Dados";

        public void GuardarTudo(
            List<Utilizador> utilizadores,
            List<Espaco> espacos,
            List<Equipamento> equipamentos,
            List<Reserva> reservas)
        {
            if (!Directory.Exists(pastaDados))
                Directory.CreateDirectory(pastaDados);

            using (StreamWriter sw = new StreamWriter(Path.Combine(pastaDados, "utilizadores.txt")))
            {
                foreach (Utilizador u in utilizadores)
                {
                    string tipo = (u is Gestor) ? "GESTOR" : "CLIENTE";
                    sw.WriteLine($"{u.Identificacao};{tipo};{u.Nome};{u.Email};{u.Password}");
                }
            }

            using (StreamWriter sw = new StreamWriter(Path.Combine(pastaDados, "espacos.txt")))
            {
                foreach (Espaco e in espacos)
                {
                    sw.WriteLine($"{e.Identificacao};{e.Nome};{e.TipoEspaco};{e.Localizacao};{e.CapacidadeMaxima};{e.Estado}");
                }
            }

            using (StreamWriter sw = new StreamWriter(Path.Combine(pastaDados, "equipamentos.txt")))
            {
                foreach (Equipamento eq in equipamentos)
                {
                    // Último campo: id do espaço associado (0 = nenhum)
                    int idEsp = espacos.Find(e => e.Equipamentos.Contains(eq))?.Identificacao ?? 0;
                    sw.WriteLine($"{eq.Identificacao};{eq.Nome};{eq.QuantidadeDisponivel};{eq.Estado};{idEsp}");
                }
            }

            using (StreamWriter sw = new StreamWriter(Path.Combine(pastaDados, "reservas.txt")))
            {
                foreach (Reserva r in reservas)
                {
                    string material = string.Join(",", r.Material.Select(m => $"{m.Key}:{m.Value}"));
                    sw.WriteLine($"{r.Identificacao};{r.Data:yyyy-MM-dd};{r.HoraInicio};{r.HoraFim};{r.Estado};{r.Cliente.Identificacao};{r.LocalReservado.Identificacao};{material}");
                }
            }
        }

        public void CarregarTudo(
            List<Utilizador> utilizadores,
            List<Espaco> espacos,
            List<Equipamento> equipamentos,
            List<Reserva> reservas)
        {
            if (!Directory.Exists(pastaDados))
                Directory.CreateDirectory(pastaDados);

            utilizadores.Clear();
            espacos.Clear();
            equipamentos.Clear();
            reservas.Clear();

            LerFicheiro("utilizadores.txt", dados =>
            {
                int id = int.Parse(dados[0]);
                Exigir(utilizadores.All(u => u.Identificacao != id), "identificação repetida");
                Exigir(dados[1] == "GESTOR" || dados[1] == "CLIENTE", "tipo de utilizador desconhecido");
                Exigir(dados[4].Length > 0, "password vazia");
                utilizadores.Add(dados[1] == "GESTOR"
                    ? new Gestor(id, dados[2], dados[3], dados[4])
                    : new Utilizador(id, dados[2], dados[3], dados[4]));
            });

            LerFicheiro("espacos.txt", dados =>
            {
                int id = int.Parse(dados[0]);
                Exigir(espacos.All(e => e.Identificacao != id), "identificação repetida");
                Espaco esp = new Espaco(id, dados[1], dados[2], dados[3], int.Parse(dados[4]));
                esp.Estado = LerEstado<EstadoEspaco>(dados[5]);
                espacos.Add(esp);
            });

            LerFicheiro("equipamentos.txt", dados =>
            {
                int id = int.Parse(dados[0]);
                Exigir(equipamentos.All(e => e.Identificacao != id), "identificação repetida");
                Equipamento novo = new Equipamento(id, dados[1], int.Parse(dados[2]), dados[3]);
                int idEspaco = dados.Length > 4 ? int.Parse(dados[4]) : 0;
                equipamentos.Add(novo);
                espacos.Find(e => e.Identificacao == idEspaco)?.Equipamentos.Add(novo);
            });

            LerFicheiro("reservas.txt", dados =>
            {
                int id = int.Parse(dados[0]);
                Exigir(reservas.All(r => r.Identificacao != id), "identificação repetida");
                DateTime data = DateTime.ParseExact(dados[1], "yyyy-MM-dd", CultureInfo.InvariantCulture);
                TimeSpan inicio = TimeSpan.Parse(dados[2], CultureInfo.InvariantCulture);
                TimeSpan fim = TimeSpan.Parse(dados[3], CultureInfo.InvariantCulture);
                Exigir(fim > inicio, "horário inválido");

                Utilizador? cliente = utilizadores.Find(u => u.Identificacao == int.Parse(dados[5]));
                Espaco? espaco = espacos.Find(e => e.Identificacao == int.Parse(dados[6]));
                Exigir(cliente != null && espaco != null, "utilizador ou espaço inexistente");

                Reserva res = new Reserva(id, data, inicio, fim, cliente!, espaco!);
                res.Estado = LerEstado<EstadoReserva>(dados[4]);
                if (dados.Length > 7)
                {
                    foreach (string par in dados[7].Split(',', StringSplitOptions.RemoveEmptyEntries))
                    {
                        string[] m = par.Split(':');
                        res.Material[int.Parse(m[0])] = int.Parse(m[1]);
                    }
                }
                reservas.Add(res);
            });
        }

        // Lê um ficheiro linha a linha. Uma linha inválida é ignorada (e registada)
        // e o ficheiro original é copiado, para não se perderem dados ao guardar.
        private void LerFicheiro(string nome, Action<string[]> tratarLinha)
        {
            string caminho = Path.Combine(pastaDados, nome);
            if (!File.Exists(caminho))
            {
                Console.WriteLine($"Aviso: o ficheiro {nome} não existe. Será criado.");
                return;
            }

            bool comErros = false;
            int numero = 0;
            foreach (string linha in File.ReadAllLines(caminho))
            {
                numero++;
                if (string.IsNullOrWhiteSpace(linha)) continue;
                try
                {
                    tratarLinha(linha.Split(';'));
                }
                catch (Exception ex) when (ex is FormatException || ex is OverflowException ||
                    ex is IndexOutOfRangeException || ex is InvalidDataException)
                {
                    comErros = true;
                    Console.WriteLine($"Aviso: {nome}, linha {numero} ignorada ({ex.Message}).");
                }
            }

            if (comErros)
            {
                string copia = $"{caminho}.{DateTime.Now:yyyyMMdd-HHmmss}.corrompido";
                File.Copy(caminho, copia, true);
                Console.WriteLine($"Aviso: cópia do ficheiro original guardada em {copia}.");
            }
        }

        private static void Exigir(bool condicao, string mensagem)
        {
            if (!condicao) throw new InvalidDataException(mensagem);
        }

        private static T LerEstado<T>(string texto) where T : struct, Enum
        {
            Exigir(Enum.TryParse(texto, out T valor) && Enum.IsDefined(valor), "estado desconhecido");
            return Enum.Parse<T>(texto);
        }
    }
}
