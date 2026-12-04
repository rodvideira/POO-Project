using System;
using System.Collections.Generic;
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

            string fichUtilizadores = Path.Combine(pastaDados, "utilizadores.txt");
            if (File.Exists(fichUtilizadores))
            {
                using (StreamReader sr = new StreamReader(fichUtilizadores))
                {
                    string? linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(linha)) continue;
                        string[] dados = linha.Split(';');
                        int id = int.Parse(dados[0]);
                        if (dados[1] == "GESTOR")
                            utilizadores.Add(new Gestor(id, dados[2], dados[3], dados[4]));
                        else
                            utilizadores.Add(new Utilizador(id, dados[2], dados[3], dados[4]));
                    }
                }
            }

            string fichEspacos = Path.Combine(pastaDados, "espacos.txt");
            if (File.Exists(fichEspacos))
            {
                using (StreamReader sr = new StreamReader(fichEspacos))
                {
                    string? linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(linha)) continue;
                        string[] dados = linha.Split(';');
                        Espaco esp = new Espaco(int.Parse(dados[0]), dados[1], dados[2], dados[3], int.Parse(dados[4]));
                        esp.Estado = Enum.Parse<EstadoEspaco>(dados[5]);
                        espacos.Add(esp);
                    }
                }
            }

            string fichEquipamentos = Path.Combine(pastaDados, "equipamentos.txt");
            if (File.Exists(fichEquipamentos))
            {
                using (StreamReader sr = new StreamReader(fichEquipamentos))
                {
                    string? linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(linha)) continue;
                        string[] dados = linha.Split(';');
                        Equipamento novo = new Equipamento(int.Parse(dados[0]), dados[1], int.Parse(dados[2]), dados[3]);
                        equipamentos.Add(novo);
                        if (dados.Length > 4)
                            espacos.Find(e => e.Identificacao == int.Parse(dados[4]))?.Equipamentos.Add(novo);
                    }
                }
            }

            string fichReservas = Path.Combine(pastaDados, "reservas.txt");
            if (File.Exists(fichReservas))
            {
                using (StreamReader sr = new StreamReader(fichReservas))
                {
                    string? linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(linha)) continue;
                        string[] dados = linha.Split(';');
                        int id = int.Parse(dados[0]);
                        DateTime data = DateTime.Parse(dados[1]);
                        TimeSpan inicio = TimeSpan.Parse(dados[2]);
                        TimeSpan fim = TimeSpan.Parse(dados[3]);
                        EstadoReserva estado = Enum.Parse<EstadoReserva>(dados[4]);
                        int idCliente = int.Parse(dados[5]);
                        int idEspaco = int.Parse(dados[6]);

                        Utilizador? cliente = null;
                        foreach (Utilizador u in utilizadores)
                        {
                            if (u.Identificacao == idCliente) cliente = u;
                        }

                        Espaco? espaco = null;
                        foreach (Espaco e in espacos)
                        {
                            if (e.Identificacao == idEspaco) espaco = e;
                        }

                        if (cliente != null && espaco != null)
                        {
                            Reserva res = new Reserva(id, data, inicio, fim, cliente, espaco);
                            res.Estado = estado;
                            if (dados.Length > 7)
                            {
                                foreach (string par in dados[7].Split(',', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    string[] m = par.Split(':');
                                    res.Material[int.Parse(m[0])] = int.Parse(m[1]);
                                }
                            }
                            reservas.Add(res);
                        }
                    }
                }
            }
        }
    }
}
