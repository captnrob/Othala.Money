CREATE TABLE [dbo].[LU_States] (
    [StateID]   INT          IDENTITY (100, 1) NOT NULL,
    [StateName] VARCHAR (50) NOT NULL,
    [StateAbbr] CHAR (2)     NOT NULL,
    CONSTRAINT [PK_LU_States] PRIMARY KEY CLUSTERED ([StateID] ASC)
);

