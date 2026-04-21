CREATE TABLE [dbo].[XeMays] (
    [Id]      INT            IDENTITY (1, 1) NOT NULL,
    [TenXe]   NVARCHAR (MAX) NOT NULL,
    [Gia]     INT            NOT NULL,
    [HinhAnh] NVARCHAR (MAX) NOT NULL,
    CONSTRAINT [PK_XeMays] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO

