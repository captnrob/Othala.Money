CREATE TABLE [dbo].[LU_BaseWageTypes] (
    [BaseWageTypeID]    INT          IDENTITY (100, 1) NOT NULL,
    [BaseWageTypeDescr] VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_LU_BaseWageTypes] PRIMARY KEY CLUSTERED ([BaseWageTypeID] ASC)
);

