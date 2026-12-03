CREATE TABLE [dbo].[PayrollCalendar] (
    [PayrollCalendarID]  INT      IDENTITY (100, 1) NOT NULL,
    [SubscriberID]       INT      NOT NULL,
    [PayrollScheduleID]  INT      NOT NULL,
    [PayrollPeriodStart] DATE     NOT NULL,
    [PayrollPeriodEnd]   DATE     NOT NULL,
    [PayrollDate]        DATE     NOT NULL,
    [CreatedBy]          INT      NULL,
    [CreatedDate]        DATETIME NULL,
    [UpdatedBy]          INT      NULL,
    [UpdatedDate]        DATETIME NULL,
    CONSTRAINT [PK_PayrollCalendar] PRIMARY KEY CLUSTERED ([PayrollCalendarID] ASC),
    CONSTRAINT [FK_PayrollCalendar_CustomerAccount] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID]),
    CONSTRAINT [FK_PayrollCalendar_PayrollSchedule] FOREIGN KEY ([PayrollScheduleID]) REFERENCES [dbo].[PayrollSchedule] ([PayrollScheduleID])
);


GO
CREATE NONCLUSTERED INDEX [IX_PayrollCalendar]
    ON [dbo].[PayrollCalendar]([SubscriberID] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_PayrollCalendar_1]
    ON [dbo].[PayrollCalendar]([PayrollPeriodStart] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_PayrollCalendar_2]
    ON [dbo].[PayrollCalendar]([PayrollPeriodEnd] ASC);

