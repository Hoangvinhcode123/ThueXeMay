CREATE TABLE [dbo].[ThanhToans] (
    [Id] INT IDENTITY (1, 1) NOT NULL,
    [DonDatXeId] INT NOT NULL,
    [SoTien] INT NOT NULL,
    [PhuongThuc] NVARCHAR (MAX) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);