CREATE TABLE [dbo].[Users] (
    [Id]      INT            IDENTITY (1, 1) NOT NULL,
    [Ten]     NVARCHAR (MAX) NOT NULL,
    [Email]   NVARCHAR (MAX) NOT NULL,
    [MatKhau] NVARCHAR (MAX) NOT NULL,
    [Role]    NVARCHAR (MAX) NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO

