CREATE TABLE [dbo].[Notes] (
    [NoteID]       INT           IDENTITY (100, 1) NOT NULL,
    [NoteText]     VARCHAR (255) NULL,
    [SubscriberID] INT           NOT NULL,
    [CreatedBy]    INT           NULL,
    [CreatedDate]  DATETIME      NULL,
    [UpdatedBy]    INT           NULL,
    [UpdatedDate]  DATETIME      NULL,
    CONSTRAINT [PK_Notes] PRIMARY KEY CLUSTERED ([NoteID] ASC),
    CONSTRAINT [FK_Notes_CustomerAccounts] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID])
);

