-- Bus Ticket Management System - SQL Server script
-- SSMS me Execute karo. Dobara chalane se bhi koi error nahi aata
-- (jo cheez pehle se bani hai usay dobara nahi banata).

IF DB_ID(N'BusTicketDB') IS NULL
    CREATE DATABASE BusTicketDB;
GO

USE BusTicketDB;
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
CREATE TABLE Customers
(
    CustomerId   INT IDENTITY(1, 1) PRIMARY KEY,
    Name         NVARCHAR(100) NOT NULL,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(100) NOT NULL
);
GO

IF OBJECT_ID(N'dbo.Buses', N'U') IS NULL
CREATE TABLE Buses
(
    BusId       INT IDENTITY(101, 1) PRIMARY KEY,
    BusName     NVARCHAR(100)  NOT NULL,
    Source      NVARCHAR(100)  NOT NULL,
    Destination NVARCHAR(100)  NOT NULL,
    Fare        DECIMAL(10, 2) NOT NULL CHECK (Fare > 0),
    TotalSeats  INT            NOT NULL CHECK (TotalSeats > 0)
);
GO

IF OBJECT_ID(N'dbo.Tickets', N'U') IS NULL
CREATE TABLE Tickets
(
    TicketId   INT IDENTITY(1001, 1) PRIMARY KEY,
    BusId      INT            NOT NULL REFERENCES Buses (BusId),
    CustomerId INT            NOT NULL REFERENCES Customers (CustomerId),
    SeatNumber INT            NOT NULL,
    Fare       DECIMAL(10, 2) NOT NULL,
    UNIQUE (BusId, SeatNumber)      -- ek seat do dafa book nahi ho sakti
);
GO

-- Sample buses (sirf tab daalti hai jab Buses table khali ho)
IF NOT EXISTS (SELECT 1 FROM Buses)
    INSERT INTO Buses (BusName, Source, Destination, Fare, TotalSeats)
    VALUES (N'Daewoo',        N'Lahore', N'Islamabad',  2500, 40),
           (N'Faisal Movers', N'Lahore', N'Multan',     1800, 35),
           (N'Skyways',       N'Lahore', N'Faisalabad', 1000, 30);
GO
