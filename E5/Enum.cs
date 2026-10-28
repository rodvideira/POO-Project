namespace GestaoDesportiva
{
    // Estados possíveis para um espaço
    public enum EstadoEspaco
    {
        DISPONIVEL,
        INDISPONIVEL
    }

    // Estados possíveis para uma reserva
    public enum EstadoReserva
    {
        PENDENTE,
        CONFIRMADA,
        CONCLUIDA,
        CANCELADA,
        EXPIRADA
    }
}