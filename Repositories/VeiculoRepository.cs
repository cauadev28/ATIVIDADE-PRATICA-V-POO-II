using Estacionamento.Data;
using Estacionamento.Enums;
using Estacionamento.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace Estacionamento.Repositories
{
    public class VeiculoRepository
    {
        public void Salvar(Veiculo veiculo)
        {
            using (var conn = Conexao.GetConnection())
            {
                conn.Open();
                string sqlCheck = "SELECT COUNT(1) FROM Veiculos WHERE Placa = @Placa";
                using (var cmdCheck = new SqlCommand(sqlCheck, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@Placa", veiculo.Placa);
                    int exists = (int)cmdCheck.ExecuteScalar();
                    
                    if (exists > 0)
                    {
                        string sqlUpdate = "UPDATE Veiculos SET Modelo = @Modelo, Cor = @Cor, TipoVeiculo = @TipoVeiculo WHERE Placa = @Placa";
                        using (var cmdUpdate = new SqlCommand(sqlUpdate, conn))
                        {
                            cmdUpdate.Parameters.AddWithValue("@Placa", veiculo.Placa);
                            cmdUpdate.Parameters.AddWithValue("@Modelo", veiculo.Modelo);
                            cmdUpdate.Parameters.AddWithValue("@Cor", veiculo.Cor);
                            cmdUpdate.Parameters.AddWithValue("@TipoVeiculo", (int)veiculo.Tipo);
                            cmdUpdate.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string sqlInsert = "INSERT INTO Veiculos (Placa, Modelo, Cor, TipoVeiculo) VALUES (@Placa, @Modelo, @Cor, @TipoVeiculo)";
                        using (var cmdInsert = new SqlCommand(sqlInsert, conn))
                        {
                            cmdInsert.Parameters.AddWithValue("@Placa", veiculo.Placa);
                            cmdInsert.Parameters.AddWithValue("@Modelo", veiculo.Modelo);
                            cmdInsert.Parameters.AddWithValue("@Cor", veiculo.Cor);
                            cmdInsert.Parameters.AddWithValue("@TipoVeiculo", (int)veiculo.Tipo);
                            cmdInsert.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        public Veiculo ObterPorPlaca(string placa)
        {
            using (var conn = Conexao.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Placa, Modelo, Cor, TipoVeiculo FROM Veiculos WHERE Placa = @Placa";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Placa", placa);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string p = reader["Placa"].ToString();
                            string m = reader["Modelo"].ToString();
                            string c = reader["Cor"].ToString();
                            TipoVeiculo tipo = (TipoVeiculo)Convert.ToInt32(reader["TipoVeiculo"]);

                            switch (tipo)
                            {
                                case TipoVeiculo.Moto:
                                    return new Moto(p, m, c);
                                case TipoVeiculo.Carro:
                                    return new Carro(p, m, c);
                                case TipoVeiculo.Caminhao:
                                    return new Caminhao(p, m, c);
                                default:
                                    throw new Exception("Tipo de veículo inválido.");
                            }
                        }
                    }
                }
            }
            return null;
        }

        public List<Veiculo> ListarTodos()
        {
            var lista = new List<Veiculo>();
            using (var conn = Conexao.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Placa, Modelo, Cor, TipoVeiculo FROM Veiculos";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string p = reader["Placa"].ToString();
                            string m = reader["Modelo"].ToString();
                            string c = reader["Cor"].ToString();
                            TipoVeiculo tipo = (TipoVeiculo)Convert.ToInt32(reader["TipoVeiculo"]);

                            switch (tipo)
                            {
                                case TipoVeiculo.Moto:
                                    lista.Add(new Moto(p, m, c));
                                    break;
                                case TipoVeiculo.Carro:
                                    lista.Add(new Carro(p, m, c));
                                    break;
                                case TipoVeiculo.Caminhao:
                                    lista.Add(new Caminhao(p, m, c));
                                    break;
                            }
                        }
                    }
                }
            }
            return lista;
        }
    }
}
