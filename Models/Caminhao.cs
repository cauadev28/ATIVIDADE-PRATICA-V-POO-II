using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public class Caminhao : Veiculo
    {
        public override TipoVeiculo Tipo => TipoVeiculo.Caminhao;
        public override decimal ValorHora => 18.00m;
        public override decimal TaxaAdicional => 15.00m; // Taxa de carga fixa

        public Caminhao(string placa, string modelo, string cor) : base(placa, modelo, cor)
        {
        }

        public override decimal CalcularValor(double minutos)
        {
            if (minutos <= 15)
            {
                return 0;
            }

            int horas;
            if (minutos <= 60)
            {
                horas = 1;
            }
            else
            {
                horas = (int)(minutos / 60);
                double resto = minutos % 60;
                if (resto > 30)
                {
                    horas++;
                }
            }

            return (horas * ValorHora) + TaxaAdicional;
        }
    }
}
