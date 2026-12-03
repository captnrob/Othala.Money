CREATE TABLE [dbo].[LU_EntityTypes] (
    [EntityTypeID]   INT          IDENTITY (100, 1) NOT NULL,
    [EntityTypeDesc] VARCHAR (50) NULL,
    CONSTRAINT [PK_LU_EntityTypes] PRIMARY KEY CLUSTERED ([EntityTypeID] ASC)
);

