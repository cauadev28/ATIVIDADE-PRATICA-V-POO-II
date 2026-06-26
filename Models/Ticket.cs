using System;

namespace Estacionamento.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string PlacaVeiculo { get; set; }
        public DateTime DataEntrada { get; set; }
        public DateTime? DataSaida { get; set; }
        public string Vaga { get; set; }
        public string Status { get; set; } // "Aberto" ou "Pago"
        public decimal? ValorTotal { get; set; }

        // Associação de objetos (POO)
        public Veiculo Veiculo { get; set; }

        public Ticket()
        {
        }

        public Ticket(string placaVeiculo, string vaga)
        {
            PlacaVeiculo = placaVeiculo;
            DataEntrada = DateTime.Now;
            Vaga = vaga;
            Status = "Aberto";
        }
    }
}
