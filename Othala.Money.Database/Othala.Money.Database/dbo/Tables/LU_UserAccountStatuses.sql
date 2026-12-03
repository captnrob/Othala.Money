CREATE TABLE [dbo].[LU_UserAccountStatuses] (
    [UserAccountStatusID]    INT          IDENTITY (100, 1) NOT NULL,
    [UserAccountStatusDescr] VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_LU_UserAccountStatuses] PRIMARY KEY CLUSTERED ([UserAccountStatusID] ASC)
);

