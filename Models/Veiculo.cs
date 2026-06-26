using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public abstract class Veiculo
    {
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public string Cor { get; set; }
        public abstract TipoVeiculo Tipo { get; }
        public abstract decimal ValorHora { get; }
        public virtual decimal TaxaAdicional => 0;

        protected Veiculo(string placa, string modelo, string cor)
        {
            Placa = placa;
            Modelo = modelo;
            Cor = cor;
        }

        public abstract decimal CalcularValor(double minutos);
    }
}
