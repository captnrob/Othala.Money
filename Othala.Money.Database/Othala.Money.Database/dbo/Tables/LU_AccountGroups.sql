CREATE TABLE [dbo].[LU_AccountGroups] (
    [AccountGroupID]   INT          IDENTITY (100, 1) NOT NULL,
    [AccountGroupDesc] VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_LU_AccountGroups] PRIMARY KEY CLUSTERED ([AccountGroupID] ASC)
);

