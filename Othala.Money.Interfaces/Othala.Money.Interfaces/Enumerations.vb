Public Enum SubscriptionLevels
	NotSet = 0
	Full = 1
	Basic = 2
	Trial = 3
	Cancelled = 4
	Expired = 5
	Deleted = 6
End Enum

Public Enum UserRoles
	Administrator = 1
	User = 2
	Owner = 3
	Limited = 4
	ReadOnlyUser = 5
End Enum
''' <summary>Values match dbo.LU_AccountTypes.AccountTypeID.</summary>
Public Enum AccountTypes
	Checking = 100
	CreditCard = 101
	Loan = 102
	Investment = 103
	Utility = 104
	Personal = 105
	Savings = 106
	CD = 107
	Mortgage = 108
	Rent = 109
	Insurance = 110
	Debt = 111
End Enum
Public Enum EntityTypes
	Bank = 1
	Creditor = 2
	Utility = 3
	InvestmentBroker = 4
	Employer = 5
	Landlord = 6
	Individual = 7
	InsuranceCompany = 8
	CreditUnion = 9
	Other = 10
End Enum
Public Enum AccountStatuses
	Active = 1
	InActive = 2
	Closed = 3
End Enum

Public Enum TransactionTypes
	Debit = 1
	Check = 2
	ACH = 3
	ATMWithdrawal = 4
	CashWithdrawal = 5
	ElectronicDebit = 6
	Deposit = 7
	Fee = 8
	InterestIncome = 9
	InterestExpense = 10
	DirectDeposit = 11
	Credit = 12
	TransferFrom = 13
	Bill = 14
	Payment = 15
	TransferTo = 16
End Enum

Public Enum UserAccountStatus
	Active = 1
	InActive = 2
	Closed = 3
End Enum

Public Enum ScheduleType
	Daily = 1
	DaysOfWeek = 2
	Weekly = 3
	SemiMonthly = 4
	BiWeekly = 5
	Monthly = 6
	Quarterly = 7
	Annually = 8
	SemiAnnually = 9
End Enum

Public Enum ReconcileCode
	Reconciled = 1
	Outstanding = 2
End Enum

Public Enum BaseWageTypes
	Hourly = 1
	Salary = 2
	Commission = 3
	PerDiem = 4
	HourlyPlusCommission = 5
	SalaryPlusCommission = 6
End Enum