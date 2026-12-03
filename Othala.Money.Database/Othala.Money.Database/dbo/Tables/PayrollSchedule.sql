CREATE TABLE [dbo].[PayrollSchedule] (
    [PayrollScheduleID]   INT          IDENTITY (100, 1) NOT NULL,
    [SubscriberID]        INT          NOT NULL,
    [EmployerID]          INT          NOT NULL,
    [PayrollScheduleDesc] VARCHAR (50) NOT NULL,
    [ScheduleTypeID]      INT          NOT NULL,
    [PayrollBaseDate]     DATE         NOT NULL,
    [CreatedBy]           INT          NULL,
    [CreatedDate]         DATETIME     NULL,
    [UpdatedBy]           INT          NULL,
    [UpdatedDate]         DATETIME     NULL,
    CONSTRAINT [PK_PayrollSchedule] PRIMARY KEY CLUSTERED ([PayrollScheduleID] ASC),
    CONSTRAINT [FK_PayrollSchedule_CustomerAccount] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID]),
    CONSTRAINT [FK_PayrollSchedule_Employer] FOREIGN KEY ([EmployerID]) REFERENCES [dbo].[Employers] ([EmployerID]),
    CONSTRAINT [FK_PayrollSchedule_ScheduleType] FOREIGN KEY ([ScheduleTypeID]) REFERENCES [dbo].[LU_ScheduleTypes] ([ScheduleTypeID])
);

