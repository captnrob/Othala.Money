



CREATE PROCEDURE [dbo].[Bills_Get](
   @UserID INT 

)
AS
BEGIN





	SELECT AccountName as BillName
		,COALESCE(ts.NextScheduleDate,NextDueDate)  as BillDate  
		,CASE WHEN COALESCE(ts.TransactionAmount,PaymentAmount) = 0 AND balance < 0 AND ag.AccountGroupDesc ='CreditCards' 
				THEN ROUND((ISNULL(ad.balance,0)*-1) * .032,0)
			WHEN COALESCE(ts.TransactionAmount,PaymentAmount) = 0 AND ag.AccountGroupDesc ='Expenses' AND ISNULL(ad.balance,0)<>0 
				THEN ISNULL(ad.balance,0)*-1 
			WHEN COALESCE(ts.TransactionAmount,PaymentAmount) = 0 AND ag.AccountGroupDesc ='Expenses' AND ISNULL(ad.balance,0)=0 
				THEN ISNULL(ad1.avgPayment,0) * -1
			ELSE COALESCE(ts.TransactionAmount,PaymentAmount) END as BillPayment 
		,CASE 
			WHEN ISNULL(ts.TransactionAmount,0) <> 0 AND ISNULL(ad.balance,0)<0 
				THEN 'Sch'
			WHEN COALESCE(ts.TransactionAmount,PaymentAmount) = 0 AND balance < 0 AND ag.AccountGroupDesc ='CreditCards' 
				THEN 'Min'
			WHEN COALESCE(ts.TransactionAmount,PaymentAmount) = 0 AND ag.AccountGroupDesc ='Expenses' AND ISNULL(ad.balance,0)<0 
				THEN 'Full'
			WHEN COALESCE(ts.TransactionAmount,PaymentAmount) = 0 AND ag.AccountGroupDesc ='Expenses' AND ISNULL(ad.balance,0)=0 
				THEN 'Avg'
			ELSE '   ' END as BillDescr
	FROM Accounts a 
	INNER JOIN dbo.Entities e ON e.EntityID=a.EntityID 
	INNER JOIN dbo.LU_AccountGroups ag ON ag.AccountGroupID = a.AccountGroupId 
	LEFT JOIN dbo.TransactionSchedule ts ON ts.CreditAccountID = a.AccountID 
	LEFT JOIN (SELECT AccountId,SUM(Amount) as balance FROM dbo.AccountDetail GROUP BY AccountId ) ad ON ad.AccountID = a.AccountID  
	LEFT JOIN (SELECT AccountId,AVG(Amount) as avgPayment FROM dbo.AccountDetail WHERE TransactionTypeID = 113 GROUP BY AccountId ) ad1 ON ad1.AccountID = a.AccountID  
	WHERE  ISNULL(COALESCE(NextDueDate,NextStatementDate),GETDATE()+365) <= DATEADD(month,12,GETDATE())  AND 
		NOT (balance = 0 AND (ag.AccountGroupDesc ='CreditCards' OR ag.AccountGroupDesc ='Loans'))  
		AND a.SubscriberId = (SELECT SubscriberId FROM dbo.Users WHERE UserAccountID=@UserId) AND 
		ag.AccountGroupDesc NOT IN ( 'Banking' ,'Investment')
	ORDER BY COALESCE(ts.NextScheduleDate,NextDueDate,NextStatementDate)  

END