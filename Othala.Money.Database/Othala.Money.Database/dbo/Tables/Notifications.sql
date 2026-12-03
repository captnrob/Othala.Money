CREATE TABLE [dbo].[Notifications] (
    [NotificationID]		INT IDENTITY (100, 1) NOT NULL,
	[NotificationDate]		DATETIME NOT NULL,
    [NotificationText]		VARCHAR (255) NULL,
    [UserId]				INT NULL, 
	[IsRead]				BIT NOT NULL Default 0,
    [CreatedBy]				INT           NULL,
    [CreatedDate]			DATETIME      NULL,
    [UpdatedBy]				INT           NULL,
    [UpdatedDate]			DATETIME      NULL,
    CONSTRAINT [PK_Notifications] PRIMARY KEY CLUSTERED ([NotificationID] ASC)
);


GO
