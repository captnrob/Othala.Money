CREATE TABLE [dbo].[UserSecurityQuestions] (
    [UserSecurityQuestionID] INT          IDENTITY (100, 1) NOT NULL,
    [UserAccountID]          INT          NOT NULL,
    [SecurityQuestionID]     INT          NOT NULL,
    [Answer]                 VARCHAR (50) NOT NULL,
    [CreatedBy]              INT          NULL,
    [CreatedDate]            DATETIME     NULL,
    [UpdatedBy]              INT          NULL,
    [UpdatedDate]            DATETIME     NULL,
    CONSTRAINT [PK_UserSecurityQuestions] PRIMARY KEY CLUSTERED ([UserSecurityQuestionID] ASC)
);

