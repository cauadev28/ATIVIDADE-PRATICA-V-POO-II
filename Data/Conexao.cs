using Microsoft.Data.SqlClient;
using System;

namespace Estacionamento.Data
{
    public static class Conexao
    {
        // Connection string para o master para poder criar o banco se necessário
        public const string MasterConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";
        
        // Connection string oficial do banco de dados do estacionamento
        public const string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=EstacionamentoDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // Método auxiliar para criar o banco de dados e as tabelas caso não existam
        public static void InicializarBanco()
        {
            try
            {
                // 1. Verifica/Cria o banco de dados no master
                using (var connMaster = new SqlConnection(MasterConnectionString))
                {
                    connMaster.Open();
                    string sqlCheckDb = "SELECT database_id FROM sys.databases WHERE name = 'EstacionamentoDb'";
                    using (var cmdCheck = new SqlCommand(sqlCheckDb, connMaster))
                    {
                        var result = cmdCheck.ExecuteScalar();
                        if (result == null)
                        {
                            string sqlCreateDb = "CREATE DATABASE EstacionamentoDb";
                            using (var cmdCreate = new SqlCommand(sqlCreateDb, connMaster))
                            {
                                cmdCreate.ExecuteNonQuery();
                                Console.WriteLine("[DB] Banco de dados EstacionamentoDb criado.");
                            }
                        }
                    }
                }

                // 2. Cria as tabelas do schema se não existirem
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    string sqlVeiculos = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Veiculos' AND xtype='U')
                        CREATE TABLE Veiculos (
                            Placa VARCHAR(10) NOT NULL PRIMARY KEY,
                            Modelo VARCHAR(50) NOT NULL,
                            Cor VARCHAR(30) NOT NULL,
                            TipoVeiculo INT NOT NULL
                        );";

                    string sqlTickets = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Tickets' AND xtype='U')
                        CREATE TABLE Tickets (
                            Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                            PlacaVeiculo VARCHAR(10) NOT NULL,
                            DataEntrada DATETIME NOT NULL,
                            DataSaida DATETIME NULL,
                            Vaga VARCHAR(10) NOT NULL,
                            Status VARCHAR(20) NOT NULL,
                            ValorTotal DECIMAL(18,2) NULL,
                            CONSTRAINT FK_Tickets_Veiculos FOREIGN KEY (PlacaVeiculo) REFERENCES Veiculos(Placa)
                        );";

                    string sqlPagamentos = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Pagamentos' AND xtype='U')
                        CREATE TABLE Pagamentos (
                            Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                            TicketId INT NOT NULL,
                            TipoPagamento INT NOT NULL,
                            Valor DECIMAL(18,2) NOT NULL,
                            DataPagamento DATETIME NOT NULL,
                            CONSTRAINT FK_Pagamentos_Tickets FOREIGN KEY (TicketId) REFERENCES Tickets(Id)
                        );";

                    using (var cmd = new SqlCommand(sqlVeiculos, conn)) { cmd.ExecuteNonQuery(); }
                    using (var cmd = new SqlCommand(sqlTickets, conn)) { cmd.ExecuteNonQuery(); }
                    using (var cmd = new SqlCommand(sqlPagamentos, conn)) { cmd.ExecuteNonQuery(); }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao inicializar banco de dados: " + ex.Message);
            }
        }
    }
}
