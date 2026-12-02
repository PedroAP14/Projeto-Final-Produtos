IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [TB_PRODUTOS] (
    [Id] int NOT NULL IDENTITY,
    [Nome] varchar(500) NOT NULL,
    [Descricao] varchar(500) NOT NULL,
    [Preco] float NOT NULL,
    [Quantidade] int NOT NULL,
    [TipoCategoria] int NOT NULL,
    CONSTRAINT [PK_TB_PRODUTOS] PRIMARY KEY ([Id])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Descricao', N'Nome', N'Preco', N'Quantidade', N'TipoCategoria') AND [object_id] = OBJECT_ID(N'[TB_PRODUTOS]'))
    SET IDENTITY_INSERT [TB_PRODUTOS] ON;
INSERT INTO [TB_PRODUTOS] ([Id], [Descricao], [Nome], [Preco], [Quantidade], [TipoCategoria])
VALUES (1, 'Banana-prata fresca in natura, polpa firme e sabor suave. Vendida por quilo', 'Banana-Prata (Kg)', 9.8699999999999992E0, 0, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Descricao', N'Nome', N'Preco', N'Quantidade', N'TipoCategoria') AND [object_id] = OBJECT_ID(N'[TB_PRODUTOS]'))
    SET IDENTITY_INSERT [TB_PRODUTOS] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261119001019_Produtos-v1', N'10.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [TB_PRODUTOS] ADD [DataHora_Criacao] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [TB_PRODUTOS] ADD [Ultima_Atualizacao] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

UPDATE [TB_PRODUTOS] SET [DataHora_Criacao] = '2026-11-25T00:00:00.0000000', [Ultima_Atualizacao] = '2026-11-25T00:00:00.0000000'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261125173606_Produtos-v1.1', N'10.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TB_PRODUTOS]') AND [c].[name] = N'Nome');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [TB_PRODUTOS] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [TB_PRODUTOS] ALTER COLUMN [Nome] varchar(500) NULL;

DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TB_PRODUTOS]') AND [c].[name] = N'Descricao');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [TB_PRODUTOS] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [TB_PRODUTOS] ALTER COLUMN [Descricao] varchar(500) NULL;

UPDATE [TB_PRODUTOS] SET [Quantidade] = 10
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DataHora_Criacao', N'Descricao', N'Nome', N'Preco', N'Quantidade', N'TipoCategoria', N'Ultima_Atualizacao') AND [object_id] = OBJECT_ID(N'[TB_PRODUTOS]'))
    SET IDENTITY_INSERT [TB_PRODUTOS] ON;
INSERT INTO [TB_PRODUTOS] ([Id], [DataHora_Criacao], [Descricao], [Nome], [Preco], [Quantidade], [TipoCategoria], [Ultima_Atualizacao])
VALUES (2, '2026-11-25T00:00:00.0000000', 'Suco 100% natural de laranja, sem adição de açúcares ou conservantes', 'Suco de Laranja Integral 1L', 12.5E0, 35, 2, '2026-11-25T00:00:00.0000000'),
(3, '2026-11-25T00:00:00.0000000', 'Fone sem fio intra-auricular com cancelamento de ruído e estojo carregador', 'Fone de Ouvido Bluetooth', 149.90000000000001E0, 15, 3, '2026-11-25T00:00:00.0000000'),
(4, '2026-11-25T00:00:00.0000000', 'Camiseta unissex 100% algodão, gola careca e corte tradicional', 'Camiseta Básica Algodão', 49.899999999999999E0, 50, 4, '2026-11-25T00:00:00.0000000'),
(5, '2026-11-25T00:00:00.0000000', 'Sabonete líquido hidratante com pH balanceado para limpeza diária', 'Sabonete Líquido Neutro 250ml', 14.199999999999999E0, 40, 5, '2026-11-25T00:00:00.0000000'),
(6, '2026-11-25T00:00:00.0000000', 'Protetor solar toque seco com proteção UVA/UVB para todos os tipos de pele', 'Protetor Solar Facial FPS 50', 64.900000000000006E0, 20, 6, '2026-11-25T00:00:00.0000000');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DataHora_Criacao', N'Descricao', N'Nome', N'Preco', N'Quantidade', N'TipoCategoria', N'Ultima_Atualizacao') AND [object_id] = OBJECT_ID(N'[TB_PRODUTOS]'))
    SET IDENTITY_INSERT [TB_PRODUTOS] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261202164759_Produtos-v1.2', N'10.0.0');

COMMIT;
GO

