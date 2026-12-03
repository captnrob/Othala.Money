CREATE TABLE [dbo].[LU_SecurityQuestions] (
    [SecurityQuestionID] INT           IDENTITY (1, 1) NOT NULL,
    [Question]           VARCHAR (100) NOT NULL,
    CONSTRAINT [PK_LU_SecurityQuestions] PRIMARY KEY CLUSTERED ([SecurityQuestionID] ASC)
);

