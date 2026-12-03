using System;
using System.Collections.Generic;

namespace GestaoDesportiva
{
    public class Gestor : Utilizador
    {
        public Gestor(int id, string nome, string email, string password)
            : base(id, nome, email, password)
        {
        }

        public void AdicionarEspaco(List<Espaco> espacos)
        {
            Console.WriteLine("\n--- ADICIONAR NOVO ESPAÇO ---");
            Console.Write("Nome do espaço: ");
            string nome = Console.ReadLine() ?? "";

            Console.Write("Tipo (Pavilhão, Campo, Sala, Piscina): ");
            string tipo = Console.ReadLine() ?? "";

            Console.Write("Localização: ");
            string local = Console.ReadLine() ?? "";

            Console.Write("Capacidade máxima: ");
            if (!int.TryParse(Console.ReadLine(), out int capacidade) || capacidade <= 0)
            {
                Console.WriteLine("Capacidade inválida.");
                return;
            }

            int novoId = 1;
            foreach (Espaco e in espacos)
            {
                if (e.Identificacao >= novoId) novoId = e.Identificacao + 1;
            }

            Espaco novoEspaco = new Espaco(novoId, nome, tipo, local, capacidade);
            espacos.Add(novoEspaco);
            Console.WriteLine($"Espaço '{nome}' adicionado com sucesso!");
        }

        public void AlterarEspaco(List<Espaco> espacos)
        {
            Console.WriteLine("\n--- ALTERAR ESPAÇO ---");
            if (espacos.Count == 0)
            {
                Console.WriteLine("Não existem espaços registados.");
                return;
            }

            foreach (Espaco e in espacos)
            {
                Console.WriteLine($"ID: {e.Identificacao} | {e.Nome} ({e.TipoEspaco}) | Capacidade: {e.CapacidadeMaxima} | Estado: {e.Estado}");
            }

            Console.Write("ID do espaço a alterar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            Espaco? espacoEncontrado = null;
            foreach (Espaco e in espacos)
            {
                if (e.Identificacao == id) espacoEncontrado = e;
            }

            if (espacoEncontrado == null)
            {
                Console.WriteLine("Espaço não encontrado.");
                return;
            }

            Console.WriteLine("1 - Alternar disponibilidade (DISPONIVEL / INDISPONIVEL)");
            Console.WriteLine("2 - Alterar nome e capacidade");
            Console.Write("Opção: ");
            string opcao = Console.ReadLine() ?? "";

            if (opcao == "1")
            {
                espacoEncontrado.Estado = (espacoEncontrado.Estado == EstadoEspaco.DISPONIVEL)
                    ? EstadoEspaco.INDISPONIVEL
                    : EstadoEspaco.DISPONIVEL;
                Console.WriteLine($"Estado alterado para: {espacoEncontrado.Estado}");
            }
            else if (opcao == "2")
            {
                Console.Write($"Novo nome (atual: {espacoEncontrado.Nome}): ");
                string novoNome = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(novoNome)) espacoEncontrado.Nome = novoNome;

                Console.Write($"Nova capacidade (atual: {espacoEncontrado.CapacidadeMaxima}): ");
                if (int.TryParse(Console.ReadLine(), out int novaCap) && novaCap > 0)
                    espacoEncontrado.CapacidadeMaxima = novaCap;

                Console.WriteLine("Dados do espaço atualizados.");
            }
        }

        public void GerirEquipamentos(List<Equipamento> equipamentos)
        {
            Console.WriteLine("\n--- GERIR EQUIPAMENTOS ---");
            Console.WriteLine("1 - Adicionar novo equipamento");
            Console.WriteLine("2 - Atualizar quantidade / estado de equipamento existente");
            Console.Write("Opção: ");
            string opcao = Console.ReadLine() ?? "";

            if (opcao == "1")
            {
                Console.Write("Nome do equipamento: ");
                string nome = Console.ReadLine() ?? "";

                Console.Write("Quantidade disponível: ");
                if (!int.TryParse(Console.ReadLine(), out int qtd) || qtd < 0)
                {
                    Console.WriteLine("Quantidade inválida.");
                    return;
                }

                Console.Write("Estado (Operacional / Em Manutenção): ");
                string estado = Console.ReadLine() ?? "Operacional";

                int novoId = 1;
                foreach (Equipamento eq in equipamentos)
                {
                    if (eq.Identificacao >= novoId) novoId = eq.Identificacao + 1;
                }

                equipamentos.Add(new Equipamento(novoId, nome, qtd, estado));
                Console.WriteLine($"Equipamento '{nome}' registado com sucesso!");
            }
            else if (opcao == "2")
            {
                foreach (Equipamento eq in equipamentos)
                {
                    Console.WriteLine($"ID: {eq.Identificacao} | {eq.Nome} | Qtd: {eq.QuantidadeDisponivel} | Estado: {eq.Estado}");
                }

                Console.Write("ID do equipamento: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("ID inválido.");
                    return;
                }

                Equipamento? encontrado = null;
                foreach (Equipamento eq in equipamentos)
                {
                    if (eq.Identificacao == id) encontrado = eq;
                }

                if (encontrado == null)
                {
                    Console.WriteLine("Equipamento não encontrado.");
                    return;
                }

                Console.Write($"Nova quantidade (atual: {encontrado.QuantidadeDisponivel}): ");
                if (int.TryParse(Console.ReadLine(), out int novaQtd) && novaQtd >= 0)
                    encontrado.QuantidadeDisponivel = novaQtd;

                Console.Write($"Novo estado (atual: {encontrado.Estado}): ");
                string novoEstado = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(novoEstado))
                    encontrado.Estado = novoEstado;

                Console.WriteLine("Equipamento atualizado.");
            }
        }

        public void AlterarEstadoReserva(List<Reserva> reservas)
        {
            Console.WriteLine("\n--- ALTERAR ESTADO DE RESERVA ---");
            if (reservas.Count == 0)
            {
                Console.WriteLine("Não existem reservas registadas.");
                return;
            }

            foreach (Reserva r in reservas)
            {
                Console.WriteLine($"ID: {r.Identificacao} | Cliente: {r.Cliente.Nome} | Espaço: {r.LocalReservado.Nome} | Data: {r.Data:dd/MM/yyyy} ({r.HoraInicio:hh\\:mm}-{r.HoraFim:hh\\:mm}) | Estado: {r.Estado}");
            }

            Console.Write("ID da reserva: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            Reserva? reservaEncontrada = null;
            foreach (Reserva r in reservas)
            {
                if (r.Identificacao == id) reservaEncontrada = r;
            }

            if (reservaEncontrada == null)
            {
                Console.WriteLine("Reserva não encontrada.");
                return;
            }

            Console.WriteLine("Novo estado: 1-PENDENTE | 2-CONFIRMADA | 3-CONCLUIDA | 4-CANCELADA | 5-EXPIRADA");
            Console.Write("Escolha: ");
            string escolha = Console.ReadLine() ?? "";

            switch (escolha)
            {
                case "1": reservaEncontrada.Estado = EstadoReserva.PENDENTE; break;
                case "2": reservaEncontrada.Estado = EstadoReserva.CONFIRMADA; break;
                case "3": reservaEncontrada.Estado = EstadoReserva.CONCLUIDA; break;
                case "4": reservaEncontrada.Estado = EstadoReserva.CANCELADA; break;
                case "5": reservaEncontrada.Estado = EstadoReserva.EXPIRADA; break;
                default:
                    Console.WriteLine("Opção inválida.");
                    return;
            }

            Console.WriteLine($"Estado da reserva #{id} alterado para {reservaEncontrada.Estado}.");
        }

        public void VisualizarRelatorios(
            List<Utilizador> utilizadores,
            List<Espaco> espacos,
            List<Equipamento> equipamentos,
            List<Reserva> reservas)
        {
            Console.WriteLine("\n=== RELATÓRIOS E ESTATÍSTICAS DO SISTEMA ===");
            Console.WriteLine($"Total de Utilizadores registados: {utilizadores.Count}");

            int disponiveis = 0;
            foreach (Espaco e in espacos)
            {
                if (e.Estado == EstadoEspaco.DISPONIVEL) disponiveis++;
            }
            Console.WriteLine($"Espaços Desportivos: {espacos.Count} (Disponíveis: {disponiveis} | Indisponíveis: {espacos.Count - disponiveis})");

            int totalUnidades = 0;
            foreach (Equipamento eq in equipamentos)
            {
                totalUnidades += eq.QuantidadeDisponivel;
            }
            Console.WriteLine($"Tipos de Equipamento: {equipamentos.Count} (Total de unidades em stock: {totalUnidades})");

            int pendentes = 0, confirmadas = 0, canceladas = 0;
            foreach (Reserva r in reservas)
            {
                if (r.Estado == EstadoReserva.PENDENTE) pendentes++;
                else if (r.Estado == EstadoReserva.CONFIRMADA) confirmadas++;
                else if (r.Estado == EstadoReserva.CANCELADA) canceladas++;
            }
            Console.WriteLine($"Total de Reservas: {reservas.Count} (Pendentes: {pendentes} | Confirmadas: {confirmadas} | Canceladas: {canceladas})");
        }
    }
}
