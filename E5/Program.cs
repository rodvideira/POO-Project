
using System;
using GestaoDesportiva;

namespace GestaoDesportiva
{
    class Program
    {
        static void Main(string[] args)
        {
            RepositorioDados repo = new RepositorioDados();
            repo.Carregar();

            Utilizador? utilizadorAtual = null;
            bool sair = false;

            while (!sair)
            {
                if (utilizadorAtual == null)
                {
                    Console.WriteLine("\n==========================================");
                    Console.WriteLine("   SISTEMA DE GESTÃO DESPORTIVA (POO)");
                    Console.WriteLine("==========================================");
                    Console.WriteLine("1 - Iniciar Sessão (Login)");
                    Console.WriteLine("2 - Registar Novo Utilizador");
                    Console.WriteLine("0 - Sair");
                    Console.Write("Escolha uma opção: ");
                    string opcao = Console.ReadLine() ?? "";

                    switch (opcao)
                    {
                        case "1":
                            Console.Write("Email (ex: gestor@estgv.ipv.pt ou sergio@estgv.ipv.pt): ");
                            string email = Console.ReadLine() ?? "";
                            Console.Write("Password (ex: 1234): ");
                            string pass = Console.ReadLine() ?? "";

                            foreach (Utilizador u in repo.Utilizadores)
                            {
                                if (u.Login(email, pass))
                                {
                                    utilizadorAtual = u;
                                    break;
                                }
                            }

                            if (utilizadorAtual != null)
                                Console.WriteLine($"\nBem-vindo(a), {utilizadorAtual.Nome}!");
                            else
                                Console.WriteLine("\nEmail ou password incorretos.");
                            break;

                        case "2":
                            Console.Write("Nome: ");
                            string nome = Console.ReadLine() ?? "";
                            Console.Write("Email: ");
                            string novoEmail = Console.ReadLine() ?? "";
                            Console.Write("Password: ");
                            string novaPass = Console.ReadLine() ?? "";
                            Console.Write("Tipo (1 - Cliente | 2 - Gestor): ");
                            string tipoConta = Console.ReadLine() ?? "1";

                            int novoId = 1;
                            foreach (Utilizador u in repo.Utilizadores)
                            {
                                if (u.Identificacao >= novoId) novoId = u.Identificacao + 1;
                            }

                            Utilizador novoUser = (tipoConta == "2")
                                ? new Gestor(novoId, nome, novoEmail, novaPass)
                                : new Utilizador(novoId, nome, novoEmail, novaPass);

                            novoUser.Registar();
                            repo.Utilizadores.Add(novoUser);
                            repo.Guardar();
                            break;

                        case "0":
                            sair = true;
                            break;

                        default:
                            Console.WriteLine("Opção inválida.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("\n==========================================");
                    Console.WriteLine($" Utilizador: {utilizadorAtual.Nome} ({(utilizadorAtual is Gestor ? "Gestor" : "Cliente")})");
                    Console.WriteLine("==========================================");
                    Console.WriteLine("1 - Consultar Perfil");
                    Console.WriteLine("2 - Listar Espaços Desportivos");
                    Console.WriteLine("3 - Listar Equipamentos");
                    Console.WriteLine("4 - Fazer Nova Reserva");
                    Console.WriteLine("5 - Consultar Minhas Reservas");

                    if (utilizadorAtual is Gestor)
                    {
                        Console.WriteLine("--- Menu Exclusivo Gestor ---");
                        Console.WriteLine("6 - Adicionar Espaço");
                        Console.WriteLine("7 - Alterar Espaço");
                        Console.WriteLine("8 - Gerir Equipamentos");
                        Console.WriteLine("9 - Alterar Estado de Reserva");
                        Console.WriteLine("10 - Visualizar Relatórios");
                    }

                    Console.WriteLine("11 - Terminar Sessão (Logout)");
                    Console.WriteLine("0 - Sair");
                    Console.Write("Escolha uma opção: ");
                    string opcao = Console.ReadLine() ?? "";

                    switch (opcao)
                    {
                        case "1":
                            utilizadorAtual.ConsultarPerfil();
                            break;

                        case "2":
                            Console.WriteLine("\n--- ESPAÇOS DESPORTIVOS ---");
                            foreach (Espaco e in repo.Espacos)
                            {
                                Console.WriteLine($"ID: {e.Identificacao} | {e.Nome} ({e.TipoEspaco}) | Local: {e.Localizacao} | Cap: {e.CapacidadeMaxima} | Estado: {e.Estado}");
                            }
                            break;

                        case "3":
                            Console.WriteLine("\n--- EQUIPAMENTOS ---");
                            foreach (Equipamento eq in repo.Equipamentos)
                            {
                                Console.WriteLine($"ID: {eq.Identificacao} | {eq.Nome} | Quantidade: {eq.QuantidadeDisponivel} | Estado: {eq.Estado}");
                            }
                            break;

                        case "4":
                            Console.WriteLine("\n--- NOVA RESERVA ---");
                            foreach (Espaco e in repo.Espacos)
                            {
                                Console.WriteLine($"ID: {e.Identificacao} | {e.Nome} | Estado: {e.Estado}");
                            }

                            Console.Write("ID do Espaço a reservar: ");
                            if (!int.TryParse(Console.ReadLine(), out int idEspaco))
                            {
                                Console.WriteLine("ID inválido.");
                                break;
                            }

                            Espaco? espacoEscolhido = null;
                            foreach (Espaco e in repo.Espacos)
                            {
                                if (e.Identificacao == idEspaco) espacoEscolhido = e;
                            }

                            if (espacoEscolhido == null)
                            {
                                Console.WriteLine("Espaço não encontrado.");
                                break;
                            }

                            if (espacoEscolhido.Estado != EstadoEspaco.DISPONIVEL)
                            {
                                Console.WriteLine("Esse espaço está indisponível neste momento.");
                                break;
                            }

                            Console.Write("Data (AAAA-MM-DD, ex: 2026-11-30): ");
                            if (!DateTime.TryParse(Console.ReadLine(), out DateTime dataRes))
                            {
                                Console.WriteLine("Data inválida.");
                                break;
                            }

                            Console.Write("Hora de início (HH:MM, ex: 10:00): ");
                            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan horaInicio))
                            {
                                Console.WriteLine("Hora inválida.");
                                break;
                            }

                            Console.Write("Hora de fim (HH:MM, ex: 11:30): ");
                            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan horaFim) || horaFim <= horaInicio)
                            {
                                Console.WriteLine("Hora de fim inválida (tem de ser depois da hora de início).");
                                break;
                            }

                            bool conflito = false;
                            foreach (Reserva r in repo.Reservas)
                            {
                                if (r.LocalReservado.Identificacao == espacoEscolhido.Identificacao &&
                                    r.Data.Date == dataRes.Date &&
                                    r.Estado != EstadoReserva.CANCELADA &&
                                    horaInicio < r.HoraFim && horaFim > r.HoraInicio)
                                {
                                    conflito = true;
                                    break;
                                }
                            }

                            if (conflito)
                            {
                                Console.WriteLine("Já existe uma reserva ativa para esse espaço nesse horário.");
                                break;
                            }

                            int idReserva = 1;
                            foreach (Reserva r in repo.Reservas)
                            {
                                if (r.Identificacao >= idReserva) idReserva = r.Identificacao + 1;
                            }

                            Reserva novaReserva = new Reserva(idReserva, dataRes, horaInicio, fim: horaFim, utilizadorAtual, espacoEscolhido);
                            repo.Reservas.Add(novaReserva);
                            repo.Guardar();
                            Console.WriteLine($"Reserva #{idReserva} registada com sucesso (Estado: {novaReserva.Estado})!");
                            break;

                        case "5":
                            Console.WriteLine("\n--- AS MINHAS RESERVAS ---");
                            bool temReservas = false;
                            foreach (Reserva r in repo.Reservas)
                            {
                                if (r.Cliente.Identificacao == utilizadorAtual.Identificacao)
                                {
                                    Console.WriteLine($"ID: #{r.Identificacao} | Espaço: {r.LocalReservado.Nome} | Data: {r.Data:dd/MM/yyyy} | {r.HoraInicio:hh\\:mm}-{r.HoraFim:hh\\:mm} | Estado: {r.Estado}");
                                    temReservas = true;
                                }
                            }
                            if (!temReservas) Console.WriteLine("Ainda não tem reservas registadas.");
                            break;

                        case "6":
                            if (utilizadorAtual is Gestor g6)
                            {
                                g6.AdicionarEspaco(repo.Espacos);
                                repo.Guardar();
                            }
                            break;

                        case "7":
                            if (utilizadorAtual is Gestor g7)
                            {
                                g7.AlterarEspaco(repo.Espacos);
                                repo.Guardar();
                            }
                            break;

                        case "8":
                            if (utilizadorAtual is Gestor g8)
                            {
                                g8.GerirEquipamentos(repo.Equipamentos);
                                repo.Guardar();
                            }
                            break;

                        case "9":
                            if (utilizadorAtual is Gestor g9)
                            {
                                g9.AlterarEstadoReserva(repo.Reservas);
                                repo.Guardar();
                            }
                            break;

                        case "10":
                            if (utilizadorAtual is Gestor g10)
                            {
                                g10.VisualizarRelatorios(repo.Utilizadores, repo.Espacos, repo.Equipamentos, repo.Reservas);
                            }
                            break;

                        case "11":
                            utilizadorAtual = null;
                            Console.WriteLine("Sessão terminada.");
                            break;

                        case "0":
                            sair = true;
                            break;

                        default:
                            Console.WriteLine("Opção inválida.");
                            break;
                    }
                }
            }

            Console.WriteLine("Programa terminado.");
        }
    }
}

