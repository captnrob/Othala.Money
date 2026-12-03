CREATE TABLE [dbo].[LU_AccountTypes] (
    [AccountTypeID]   INT          IDENTITY (100, 1) NOT NULL,
    [AccountTypeDesc] VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_LU_AccountTypes] PRIMARY KEY CLUSTERED ([AccountTypeID] ASC)
);

