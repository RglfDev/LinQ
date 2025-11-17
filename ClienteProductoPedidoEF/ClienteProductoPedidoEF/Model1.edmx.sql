
-- --------------------------------------------------
-- Entity Designer DDL Script for SQL Server 2005, 2008, 2012 and Azure
-- --------------------------------------------------
-- Date Created: 10/29/2025 19:18:47
-- Generated from EDMX file: C:\Users\Alumnos MCSD Tarde\Desktop\VS\ClienteProductoPedidoEF\ClienteProductoPedidoEF\Model1.edmx
-- --------------------------------------------------

SET QUOTED_IDENTIFIER OFF;
GO
USE [TiendaTelefonos];
GO
IF SCHEMA_ID(N'dbo') IS NULL EXECUTE(N'CREATE SCHEMA [dbo]');
GO

-- --------------------------------------------------
-- Dropping existing FOREIGN KEY constraints
-- --------------------------------------------------


-- --------------------------------------------------
-- Dropping existing tables
-- --------------------------------------------------


-- --------------------------------------------------
-- Creating all tables
-- --------------------------------------------------

-- Creating table 'Clientes'
CREATE TABLE [dbo].[Clientes] (
    [Id_Client] int IDENTITY(1,1) NOT NULL,
    [CompanyName] nvarchar(max)  NOT NULL,
    [Address] nvarchar(max)  NOT NULL,
    [Phone] nvarchar(max)  NOT NULL
);
GO

-- Creating table 'Productos'
CREATE TABLE [dbo].[Productos] (
    [Id_Product] int IDENTITY(1,1) NOT NULL,
    [ProductName] nvarchar(max)  NOT NULL,
    [UnitPrice] int  NOT NULL
);
GO

-- Creating table 'Orders'
CREATE TABLE [dbo].[Orders] (
    [Id_Order] int IDENTITY(1,1) NOT NULL,
    [Quantity] int  NOT NULL,
    [Client] int  NOT NULL,
    [Product] int  NOT NULL,
    [Clientes_Id_Client] int  NOT NULL,
    [Productos_Id_Product] int  NOT NULL
);
GO

-- --------------------------------------------------
-- Creating all PRIMARY KEY constraints
-- --------------------------------------------------

-- Creating primary key on [Id_Client] in table 'Clientes'
ALTER TABLE [dbo].[Clientes]
ADD CONSTRAINT [PK_Clientes]
    PRIMARY KEY CLUSTERED ([Id_Client] ASC);
GO

-- Creating primary key on [Id_Product] in table 'Productos'
ALTER TABLE [dbo].[Productos]
ADD CONSTRAINT [PK_Productos]
    PRIMARY KEY CLUSTERED ([Id_Product] ASC);
GO

-- Creating primary key on [Id_Order] in table 'Orders'
ALTER TABLE [dbo].[Orders]
ADD CONSTRAINT [PK_Orders]
    PRIMARY KEY CLUSTERED ([Id_Order] ASC);
GO

-- --------------------------------------------------
-- Creating all FOREIGN KEY constraints
-- --------------------------------------------------

-- Creating foreign key on [Clientes_Id_Client] in table 'Orders'
ALTER TABLE [dbo].[Orders]
ADD CONSTRAINT [FK_ClientesOrders]
    FOREIGN KEY ([Clientes_Id_Client])
    REFERENCES [dbo].[Clientes]
        ([Id_Client])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_ClientesOrders'
CREATE INDEX [IX_FK_ClientesOrders]
ON [dbo].[Orders]
    ([Clientes_Id_Client]);
GO

-- Creating foreign key on [Productos_Id_Product] in table 'Orders'
ALTER TABLE [dbo].[Orders]
ADD CONSTRAINT [FK_ProductosOrders]
    FOREIGN KEY ([Productos_Id_Product])
    REFERENCES [dbo].[Productos]
        ([Id_Product])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_ProductosOrders'
CREATE INDEX [IX_FK_ProductosOrders]
ON [dbo].[Orders]
    ([Productos_Id_Product]);
GO

-- --------------------------------------------------
-- Script has ended
-- --------------------------------------------------