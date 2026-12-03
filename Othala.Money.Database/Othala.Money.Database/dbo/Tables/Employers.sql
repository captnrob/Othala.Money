CREATE TABLE [dbo].[Employers] (
    [EmployerID]    INT           IDENTITY (100, 1) NOT NULL,
    [EmployerName]  VARCHAR (50)  NOT NULL,
    [PayrollURL]    VARCHAR (100) NULL,
    [NoteID]        INT           NULL,
    [SubscriberID]  INT           NOT NULL,
    [AddressID]     BIGINT        NULL,
    [EmployerPhone] VARCHAR (20)  NULL,
    [CreatedBy]     INT           NULL,
    [CreatedDate]   DATETIME      NULL,
    [UpdatedBy]     INT           NULL,
    [UpdatedDate]   DATETIME      NULL,
    CONSTRAINT [PK_Employers] PRIMARY KEY CLUSTERED ([EmployerID] ASC),
    CONSTRAINT [FK_Employers_AddressID] FOREIGN KEY ([AddressID]) REFERENCES [dbo].[Addresses] ([AddressID]),
    CONSTRAINT [FK_Employers_CustomerAccountID] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID]),
    CONSTRAINT [FK_Employers_Notes] FOREIGN KEY ([NoteID]) REFERENCES [dbo].[Notes] ([NoteID])
);

