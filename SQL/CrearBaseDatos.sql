CREATE DATABASE BrazoRobotDB;
GO

USE BrazoRobotDB;
GO

CREATE TABLE controlOperaciones (
    id INT IDENTITY(1,1) PRIMARY KEY,
    hora DATETIME2 NOT NULL,
    categoria NVARCHAR(50) NOT NULL,
    operacion NVARCHAR(255) NOT NULL
);