CREATE TABLE [dbo].[Entities] (
    [EntityID]      INT           IDENTITY (100, 1) NOT NULL,
    [EntityName]    VARCHAR (100) NOT NULL,
    [EntityPhone]   VARCHAR (50)  NULL,
    [EntityURL]     VARCHAR (255) NULL,
    [EntityTypeID]  INT           NOT NULL,
    [NoteID]        INT           NULL,
    [RoutingNumber] VARCHAR (20)  NULL,
    [AddressID]     BIGINT        NULL,
    [FaxNumber]     VARCHAR (20)  NULL,
    [ContactEmail]  VARCHAR (100) NULL,
    [SubscriberID]  INT           NOT NULL,
    [CreatedBy]     INT           NULL,
    [CreatedDate]   DATETIME      NULL,
    [UpdatedBy]     INT           NULL,
    [UpdatedDate]   DATETIME      NULL,
    CONSTRAINT [PK_Entities] PRIMARY KEY CLUSTERED ([EntityID] ASC),
    CONSTRAINT [FK_Entities_Address] FOREIGN KEY ([AddressID]) REFERENCES [dbo].[Addresses] ([AddressID]),
    CONSTRAINT [FK_Entities_CustomerAccountID] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID]),
    CONSTRAINT [FK_Entities_EntityType] FOREIGN KEY ([EntityTypeID]) REFERENCES [dbo].[LU_EntityTypes] ([EntityTypeID]),
    CONSTRAINT [FK_Entities_NoteID] FOREIGN KEY ([NoteID]) REFERENCES [dbo].[Notes] ([NoteID])
);


GO
ALTER TABLE [dbo].[Entities] NOCHECK CONSTRAINT [FK_Entities_Address];

