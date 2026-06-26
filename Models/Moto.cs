using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public class Moto : Veiculo
    {
        public override TipoVeiculo Tipo => TipoVeiculo.Moto;
        public override decimal ValorHora => 5.00m;

        public Moto(string placa, string modelo, string cor) : base(placa, modelo, cor)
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

            return horas * ValorHora;
        }
    }
}
