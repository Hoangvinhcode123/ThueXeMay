CREATE TABLE [dbo].[DonDatXes] (
    [Id]         INT            IDENTITY (1, 1) NOT NULL,
    [TenXe]      NVARCHAR (MAX) NOT NULL,
    [Gia]        INT            NOT NULL,
    [HinhAnh]    NVARCHAR (MAX) NOT NULL,
    [TenKhach]   NVARCHAR (MAX) NOT NULL,
    [SDT]        NVARCHAR (MAX) NOT NULL,
    [DiaChiNhan] NVARCHAR (MAX) NOT NULL,
    [DiaChiTra]  NVARCHAR (MAX) NOT NULL,
    [Payment]    NVARCHAR (MAX) NOT NULL,
    [TrangThai]  NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    CONSTRAINT [PK_DonDatXes] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO

