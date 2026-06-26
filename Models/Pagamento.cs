using Estacionamento.Enums;
using System;

namespace Estacionamento.Models
{
    public class Pagamento
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public TipoPagamento Tipo { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataPagamento { get; set; }

        public Pagamento()
        {
        }

        public Pagamento(int ticketId, TipoPagamento tipo, decimal valor)
        {
            TicketId = ticketId;
            Tipo = tipo;
            Valor = valor;
            DataPagamento = DateTime.Now;
        }
    }
}
