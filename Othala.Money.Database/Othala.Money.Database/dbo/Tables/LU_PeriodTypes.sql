CREATE TABLE [dbo].[LU_PeriodTypes] (
    [PeriodTypeID]   INT          IDENTITY (1, 1) NOT NULL,
    [PeriodType] VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_LU_PeriodTypes] PRIMARY KEY CLUSTERED ([PeriodTypeID] ASC)
);

