CREATE TABLE [dbo].[LU_ScheduleTypes] (
    [ScheduleTypeID]   INT          IDENTITY (100, 1) NOT NULL,
    [ScheduleTypeDesc] VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_LU_ScheduleTypes] PRIMARY KEY CLUSTERED ([ScheduleTypeID] ASC)
);

