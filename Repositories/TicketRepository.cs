using Estacionamento.Data;
using Estacionamento.Enums;
using Estacionamento.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace Estacionamento.Repositories
{
    public class TicketRepository
    {
        private readonly VeiculoRepository _veiculoRepository = new VeiculoRepository();

        public void RegistrarEntrada(Ticket ticket)
        {
            if (ticket.Veiculo != null)
            {
                _veiculoRepository.Salvar(ticket.Veiculo);
            }

            using (var conn = Conexao.GetConnection())
            {
                conn.Open();
                string sql = @"
                    INSERT INTO Tickets (PlacaVeiculo, DataEntrada, Vaga, Status, ValorTotal) 
                    VALUES (@PlacaVeiculo, @DataEntrada, @Vaga, @Status, @ValorTotal);
                    SELECT CAST(scope_identity() AS int);";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@PlacaVeiculo", ticket.PlacaVeiculo);
                    cmd.Parameters.AddWithValue("@DataEntrada", ticket.DataEntrada);
                    cmd.Parameters.AddWithValue("@Vaga", ticket.Vaga);
                    cmd.Parameters.AddWithValue("@Status", ticket.Status);
                    cmd.Parameters.AddWithValue("@ValorTotal", (object)ticket.ValorTotal ?? DBNull.Value);

                    ticket.Id = (int)cmd.ExecuteScalar();
                }
            }
        }

        public Ticket ObterAbertoPorPlaca(string placa)
        {
            using (var conn = Conexao.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, PlacaVeiculo, DataEntrada, DataSaida, Vaga, Status, ValorTotal FROM Tickets WHERE PlacaVeiculo = @PlacaVeiculo AND Status = 'Aberto'";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@PlacaVeiculo", placa);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var ticket = new Ticket
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                PlacaVeiculo = reader["PlacaVeiculo"].ToString(),
                                DataEntrada = Convert.ToDateTime(reader["DataEntrada"]),
                                DataSaida = reader["DataSaida"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DataSaida"]),
                                Vaga = reader["Vaga"].ToString(),
                                Status = reader["Status"].ToString(),
                                ValorTotal = reader["ValorTotal"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["ValorTotal"])
                            };

                            ticket.Veiculo = _veiculoRepository.ObterPorPlaca(ticket.PlacaVeiculo);
                            return ticket;
                        }
                    }
                }
            }
            return null;
        }

        public Ticket ObterPorId(int id)
        {
            using (var conn = Conexao.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, PlacaVeiculo, DataEntrada, DataSaida, Vaga, Status, ValorTotal FROM Tickets WHERE Id = @Id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var ticket = new Ticket
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                PlacaVeiculo = reader["PlacaVeiculo"].ToString(),
                                DataEntrada = Convert.ToDateTime(reader["DataEntrada"]),
                                DataSaida = reader["DataSaida"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DataSaida"]),
                                Vaga = reader["Vaga"].ToString(),
                                Status = reader["Status"].ToString(),
                                ValorTotal = reader["ValorTotal"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["ValorTotal"])
                            };

                            ticket.Veiculo = _veiculoRepository.ObterPorPlaca(ticket.PlacaVeiculo);
                            return ticket;
                        }
                    }
                }
            }
            return null;
        }

        public void RegistrarSaida(Ticket ticket)
        {
            using (var conn = Conexao.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Tickets SET DataSaida = @DataSaida, Status = @Status, ValorTotal = @ValorTotal WHERE Id = @Id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", ticket.Id);
                    cmd.Parameters.AddWithValue("@DataSaida", (object)ticket.DataSaida ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", ticket.Status);
                    cmd.Parameters.AddWithValue("@ValorTotal", (object)ticket.ValorTotal ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void RegistrarPagamento(Pagamento pagamento)
        {
            using (var conn = Conexao.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Pagamentos (TicketId, TipoPagamento, Valor, DataPagamento) VALUES (@TicketId, @TipoPagamento, @Valor, @DataPagamento)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TicketId", pagamento.TicketId);
                    cmd.Parameters.AddWithValue("@TipoPagamento", (int)pagamento.Tipo);
                    cmd.Parameters.AddWithValue("@Valor", pagamento.Valor);
                    cmd.Parameters.AddWithValue("@DataPagamento", pagamento.DataPagamento);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Ticket> ListarAbertos()
        {
            var abertos = new List<Ticket>();
            using (var conn = Conexao.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, PlacaVeiculo, DataEntrada, Vaga, Status, ValorTotal FROM Tickets WHERE Status = 'Aberto'";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var ticket = new Ticket
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                PlacaVeiculo = reader["PlacaVeiculo"].ToString(),
                                DataEntrada = Convert.ToDateTime(reader["DataEntrada"]),
                                DataSaida = null,
                                Vaga = reader["Vaga"].ToString(),
                                Status = reader["Status"].ToString(),
                                ValorTotal = reader["ValorTotal"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["ValorTotal"])
                            };
                            abertos.Add(ticket);
                        }
                    }
                }
            }

            foreach (var t in abertos)
            {
                t.Veiculo = _veiculoRepository.ObterPorPlaca(t.PlacaVeiculo);
            }

            return abertos;
        }
    }
}
