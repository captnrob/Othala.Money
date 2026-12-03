CREATE TABLE [dbo].[UserTokens] (
    [TokenID]     INT      IDENTITY (1, 1) NOT NULL,
    [UserID]      INT      NOT NULL,
    [TokenDate]   DATETIME NOT NULL,
    [ExpiresDate] DATETIME NOT NULL,
    CONSTRAINT [PK_UserTokens] PRIMARY KEY CLUSTERED ([TokenID] ASC)
);

