-- Script de Criação do Banco de Dados e Schema
-- Atividade Prática IV / V - Programação Orientada a Objetos II

-- 1. Criação do Banco de Dados
CREATE DATABASE EstacionamentoDb;
GO

USE EstacionamentoDb;
GO

-- 2. Criação da Tabela de Veículos
CREATE TABLE Veiculos (
    Placa VARCHAR(10) NOT NULL PRIMARY KEY,
    Modelo VARCHAR(50) NOT NULL,
    Cor VARCHAR(30) NOT NULL,
    TipoVeiculo INT NOT NULL -- 0: Moto, 1: Carro, 2: Caminhão
);
GO

-- 3. Criação da Tabela de Tickets (Entrada/Saída)
CREATE TABLE Tickets (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    PlacaVeiculo VARCHAR(10) NOT NULL,
    DataEntrada DATETIME NOT NULL,
    DataSaida DATETIME NULL,
    Vaga VARCHAR(10) NOT NULL,
    Status VARCHAR(20) NOT NULL, -- 'Aberto', 'Pago'
    ValorTotal DECIMAL(18,2) NULL,
    CONSTRAINT FK_Tickets_Veiculos FOREIGN KEY (PlacaVeiculo) REFERENCES Veiculos(Placa)
);
GO

-- 4. Criação da Tabela de Pagamentos realizados
CREATE TABLE Pagamentos (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    TicketId INT NOT NULL,
    TipoPagamento INT NOT NULL, -- 0: Dinheiro, 1: Cartão
    Valor DECIMAL(18,2) NOT NULL,
    DataPagamento DATETIME NOT NULL,
    CONSTRAINT FK_Pagamentos_Tickets FOREIGN KEY (TicketId) REFERENCES Tickets(Id)
);
GO


-- ======================================================
-- SCRIPTS ADICIONAIS (Exemplos de Consultas para testes)
-- ======================================================

-- Consultar todos os veículos cadastrados:
-- SELECT * FROM Veiculos;

-- Consultar tickets atualmente em aberto (veículos no estacionamento):
-- SELECT * FROM Tickets WHERE Status = 'Aberto';

-- Relatório de pagamentos com detalhes do veículo:
-- SELECT p.Id, t.PlacaVeiculo, v.Modelo, p.Valor, p.DataPagamento, 
--        CASE p.TipoPagamento WHEN 0 THEN 'Dinheiro' WHEN 1 THEN 'Cartão' END AS FormaPagamento
-- FROM Pagamentos p
-- INNER JOIN Tickets t ON p.TicketId = t.Id
-- INNER JOIN Veiculos v ON t.PlacaVeiculo = v.Placa;
