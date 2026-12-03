CREATE TABLE [dbo].[LU_FilingStatuses] (
    [FilingStatusID]    INT          IDENTITY (100, 1) NOT NULL,
    [FilingStatusDescr] VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_LU_FilingStatuses] PRIMARY KEY CLUSTERED ([FilingStatusID] ASC)
);

