CREATE TABLE [dbo].[LU_AccountStatus] (
    [AccountStatusId]   INT          NOT NULL,
    [AccountStatusDesc] VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_LU_AccountStatus] PRIMARY KEY CLUSTERED ([AccountStatusId] ASC)
);

