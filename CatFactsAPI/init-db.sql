-- Script para crear la base de datos y tabla de historial de búsquedas
-- Ejecutar este script en SQL Server antes de ejecutar la API

USE master;
GO

-- Crear la base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'CatFactsDB')
BEGIN
    CREATE DATABASE CatFactsDB;
END
GO

USE CatFactsDB;
GO

-- Crear la tabla de historial de búsquedas
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'HistorialBusquedas')
BEGIN
    CREATE TABLE HistorialBusquedas (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FechaBusqueda DATETIME2 NOT NULL,
        DatoCompleto NVARCHAR(MAX) NOT NULL,
        ConsultaBusqueda NVARCHAR(100) NOT NULL,
        UrlGif NVARCHAR(500) NULL
    );
END
GO

-- Crear índice para mejorar el rendimiento de consultas por fecha
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_HistorialBusquedas_FechaBusqueda')
BEGIN
    CREATE INDEX IX_HistorialBusquedas_FechaBusqueda ON HistorialBusquedas(FechaBusqueda DESC);
END
GO
