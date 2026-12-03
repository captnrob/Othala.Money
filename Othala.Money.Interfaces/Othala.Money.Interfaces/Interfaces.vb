Imports Othala.Core.Interfaces
Imports System.Security.Principal


Public Interface IAddress
	Inherits IOthalaBusinessBase
	Property AddressStreet1() As String
	Property AddressStreet2() As String
	Property AddressCity() As String
	Property AddressState() As String
	Property AddressZip() As String
	Property DoNotDelete As Boolean

End Interface

Public Interface IReadOnlyAddress
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property AddressStreet1() As String
	ReadOnly Property AddressStreet2() As String
	ReadOnly Property AddressCity() As String
	ReadOnly Property AddressState() As String
	ReadOnly Property AddressZip() As String
	ReadOnly Property DoNotDelete As Boolean
End Interface


Public Interface ISubscriber
	Inherits IOthalaBusinessBase
	ReadOnly Property SubscriberID() As Integer
	Property FirstName() As String
	Property LastName() As String
	ReadOnly Property Address() As IAddress
	ReadOnly Property AccountCreatedDate() As Date
	ReadOnly Property AccountClosedDate() As Date
	Property SubscriptionLevel() As SubscriptionLevels
End Interface

Public Interface IReadOnlySubscriber
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property SubscriberID() As Integer
	ReadOnly Property FirstName() As String
	ReadOnly Property LastName() As String
	ReadOnly Property Address() As IReadOnlyAddress
	ReadOnly Property AccountCreatedDate() As Date
	ReadOnly Property AccountClosedDate() As Date
	ReadOnly Property SubscriptionLevel() As SubscriptionLevels
End Interface

Public Interface ISubscribers
	Inherits IOthalaListBase
End Interface

Public Interface IReadOnlySubscribers
	Inherits IOthalaReadOnlyBusinessListBase

End Interface



Public Interface IUser
	Inherits IOthalaBusinessBase
	ReadOnly Property UserAccountID() As Integer
	Property UserAccountName() As String
	Property UserFirstName() As String
	Property UserLastName() As String
	ReadOnly Property AccountCreated() As Date
	Property UserLoginName() As String
	Property UserAccountStatusID() As UserAccountStatus
	ReadOnly Property LastLoginDate() As Date
	Property UserRoleID() As UserRoles
	Property UserEmailAddress() As String
	Property SubscriberID() As Integer
	ReadOnly Property MustChangePassword() As Boolean
	Sub ChangePassword(NewPassword As String)
	ReadOnly Property UserToken() As IUserToken
End Interface

Public Interface IReadOnlyUser
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property UserAccountID() As Integer
	ReadOnly Property UserAccountName() As String
	ReadOnly Property UserFirstName() As String
	ReadOnly Property UserLastName() As String
	ReadOnly Property AccountCreated() As Date
	ReadOnly Property UserLoginName() As String
	ReadOnly Property UserAccountStatusID() As UserAccountStatus
	ReadOnly Property LastLoginDate() As Date
	ReadOnly Property UserRoleID() As UserRoles
	ReadOnly Property UserEmailAddress() As String
	ReadOnly Property SubscriberID() As Integer
	ReadOnly Property MustChangePassword() As Boolean
	''' <summary>Marks the user as signed in. Called by ObjectFactory.AuthenticateUser after it has verified the password.</summary>
	Sub MarkAuthenticated()
	ReadOnly Property IsAuthenticated As Boolean
    Property UserToken() As IUserToken
End Interface

Public Interface IUsers
	Inherits IOthalaListBase

	ReadOnly Property SubscriberID
	Sub SetSubscriberID(iSubscriberID As Integer)
	Function FindByUserName(userName As String) As IUser
	Function FindByEmailAddress(emailAddress As String) As IUser
End Interface

Public Interface IReadOnlyUsers
	Inherits IOthalaReadOnlyBusinessListBase

	ReadOnly Property SubscriberID
	Sub SetSubscriberID(iSubscriberID As Integer)
	Function FindByUserName(userName As String) As IReadOnlyUser
	Function FindByEmailAddress(emailAddress As String) As IReadOnlyUser

End Interface



Public Interface ISubscriberOption
	Inherits IOthalaBusinessBase
	ReadOnly Property SubscriberOptionID() As Integer
	Property OptionName() As String
	Property OptionSetting() As Integer
End Interface

Public Interface IReadOnlySubscriberOption
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property SubscriberOptionID() As Integer
	ReadOnly Property OptionName() As String
	ReadOnly Property OptionSetting() As Integer
End Interface

Public Interface ISubscriberOptions
	Inherits IOthalaListBase


End Interface

Public Interface IReadOnlySubscriberOptions
	Inherits IOthalaReadOnlyBusinessListBase



End Interface



Public Interface IUserAccountOption
	Inherits IOthalaBusinessBase
	ReadOnly Property UserAccountOptionID() As Integer
	Property UserAccountID() As String
	Property OptionName() As String
	Property OptionSetting() As Integer
End Interface

Public Interface IReadOnlyUserAccountOption
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property UserAccountOptionID() As Integer
	ReadOnly Property UserAccountID() As String
	ReadOnly Property OptionName() As String
	ReadOnly Property OptionSetting() As Integer
End Interface

Public Interface IUserAccountOptions
	Inherits IOthalaListBase

	ReadOnly Property UserAccountID
	Sub SetUserAccountID(iUserAccountID As Integer)

End Interface

Public Interface IReadOnlyUserAccountOptions
	Inherits IOthalaReadOnlyBusinessListBase

	ReadOnly Property UserAccountID
	Sub SetUserAccountID(iUserAccountID As Integer)

End Interface



Public Interface INote
	Inherits IOthalaBusinessBase
	ReadOnly Property NoteID() As Integer
	Property NoteText() As String
End Interface

Public Interface IReadOnlyNote
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property NoteID() As Integer
	ReadOnly Property NoteText() As String
End Interface



Public Interface IEntity
	Inherits IOthalaBusinessBase
	ReadOnly Property EntityID() As Integer
	Property EntityName() As String
	Property EntityPhone() As String
	Property EntityURL() As String
	Property EntityType() As EntityTypes
	ReadOnly Property Note() As INote
	Property RoutingNumber() As String
	ReadOnly Property Address() As IAddress
	Property EntityFax() As String
	Property ContactEmail() As String
End Interface

Public Interface IReadOnlyEntity
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property EntityID() As Integer
	ReadOnly Property EntityName() As String
	ReadOnly Property EntityPhone() As String
	ReadOnly Property EntityURL() As String
	ReadOnly Property EntityType() As EntityTypes
	ReadOnly Property Note() As IReadOnlyNote
	ReadOnly Property RoutingNumber() As String
	ReadOnly Property Address() As IReadOnlyAddress
	ReadOnly Property EntityFax() As String
	ReadOnly Property ContactEmail() As String
End Interface

Public Interface IEntities
	Inherits IOthalaListBase
End Interface

Public Interface IReadOnlyEntities
	Inherits IOthalaReadOnlyBusinessListBase
End Interface



Public Interface IEmployer
	Inherits IOthalaBusinessBase
	ReadOnly Property EmployerID() As Integer
	Property EmployerName() As String
	Property PayrollURL() As String
	ReadOnly Property Note() As INote
	ReadOnly Property Address() As IAddress
	Property EmployerPhone() As String
End Interface

Public Interface IReadOnlyEmployer
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property EmployerID() As Integer
	ReadOnly Property EmployerName() As String
	ReadOnly Property PayrollURL() As String
	ReadOnly Property Note() As IReadOnlyNote
	ReadOnly Property Address() As IReadOnlyAddress
	ReadOnly Property EmployerPhone() As String
End Interface

Public Interface IEmployers
	Inherits IOthalaListBase


End Interface

Public Interface IReadOnlyEmployers
	Inherits IOthalaReadOnlyBusinessListBase


End Interface



Public Interface IPayrollSchedule
	Inherits IOthalaBusinessBase
	ReadOnly Property PayrollScheduleID As Integer
	Property EmployerID() As Integer
	Property PayrollScheduleDesc() As String
	Property ScheduleTypeID() As ScheduleType
	Property PayrollBaseDate() As Date
End Interface

Public Interface IReadOnlyPayrollSchedule
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property PayrollScheduleID As Integer
	ReadOnly Property EmployerID() As Integer
	ReadOnly Property PayrollScheduleDesc() As String
	ReadOnly Property ScheduleTypeID() As ScheduleType
	ReadOnly Property PayrollBaseDate() As Date
End Interface

Public Interface IPayrollSchedules
	Inherits IOthalaListBase
	ReadOnly Property EmployerID
	Sub SetEmployerID(iEmployerID As Integer)

End Interface

Public Interface IReadOnlyPayrollSchedules
	Inherits IOthalaReadOnlyBusinessListBase
	ReadOnly Property EmployerID
	Sub SetEmployerID(iEmployerID As Integer)

End Interface



Public Interface ISubscriberAsset
	Inherits IOthalaBusinessBase
	ReadOnly Property AssetID() As Integer
	Property AssetValue() As Double
	Property AssetName() As String
End Interface

Public Interface IReadOnlySubscriberAsset
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property AssetID() As Integer
	ReadOnly Property AssetValue() As Double
	ReadOnly Property AssetName() As String
End Interface

Public Interface ISubscriberAssets
	Inherits IOthalaListBase
	ReadOnly Property TotalAssets() As Double
End Interface

Public Interface IReadOnlySubscriberAssets
	Inherits IOthalaReadOnlyBusinessListBase
	ReadOnly Property TotalAssets() As Double
End Interface



Public Interface IPayrollCalendarRecord
	Inherits IOthalaBusinessBase
	ReadOnly Property PayrollCalendarID() As Integer
	Property PayrollScheduleID() As Integer
	Property PayrollPeriodStart() As Date
	Property PayrollPeriodEnd() As Date
	Property PayrollDate() As Date
End Interface

Public Interface IReadOnlyPayrollCalendarRecord
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property PayrollCalendarID() As Integer
	ReadOnly Property PayrollScheduleID() As Integer
	ReadOnly Property PayrollPeriodStart() As Date
	ReadOnly Property PayrollPeriodEnd() As Date
	ReadOnly Property PayrollDate() As Date
End Interface

Public Interface IPayrollCalendar
	Inherits IOthalaListBase
	Sub SetPayrollScheduleID(iPayrollScheduleID As Integer)
	ReadOnly Property PayrollScheduleID As Integer
	Property StartDate As Date
	Property EndDate As Date

	Sub SortByPayrollDate(ByVal SortType As SortType)
End Interface

Public Interface IReadOnlyPayrollCalendar
	Inherits IOthalaReadOnlyBusinessListBase
	Sub SetPayrollScheduleID(iPayrollScheduleID As Integer)
	ReadOnly Property PayrollScheduleID As Integer
	Property StartDate As Date
	Property EndDate As Date
	Sub SortByPayrollDate(ByVal SortType As SortType)
End Interface



Public Interface IEmployee
	Inherits IOthalaBusinessBase
	ReadOnly Property EmployeeID() As Integer
	Property EmployeeFirstName() As String
	Property EmployeeLastName() As String
	Property DateOfHire() As Date
	Property DateTerminated() As Date
	Property EmployerID() As Integer
End Interface

Public Interface IReadOnlyEmployee
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property EmployeeID() As Integer
	ReadOnly Property EmployeeFirstName() As String
	ReadOnly Property EmployeeLastName() As String
	ReadOnly Property DateOfHire() As Date
	ReadOnly Property DateTerminated() As Date
	ReadOnly Property EmployerID() As Integer
End Interface

Public Interface IEmployees
	Inherits IOthalaListBase
	ReadOnly Property EmployerID
	Sub SetEmployerID(iEmployerID As Integer)
End Interface

Public Interface IReadOnlyEmployees
	Inherits IOthalaReadOnlyBusinessListBase
	ReadOnly Property EmployerID
	Sub SetEmployerID(iEmployerID As Integer)
End Interface



Public Interface IBudgetCategory
	Inherits IOthalaBusinessBase
	ReadOnly Property BudgetCategoryID() As Integer
	Property BudgetCategoryDesc() As String
End Interface

Public Interface IReadOnlyBudgetCategory
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property BudgetCategoryID() As Integer
	ReadOnly Property BudgetCategoryDesc() As String
End Interface

Public Interface IBudgetCategories
	Inherits IOthalaListBase
End Interface

Public Interface IReadOnlyBudgetCategories
	Inherits IOthalaReadOnlyBusinessListBase
End Interface



Public Interface IBudget
	Inherits IOthalaBusinessBase
	ReadOnly Property BudgetID() As Integer
	Property BudgetName() As String
	Property IsDefault() As Boolean
End Interface

Public Interface IReadOnlyBudget
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property BudgetID() As Integer
	ReadOnly Property BudgetName() As String
	ReadOnly Property IsDefault() As Boolean
End Interface

Public Interface IBudgets
	Inherits IOthalaListBase

End Interface

Public Interface IReadOnlyBudgets
	Inherits IOthalaReadOnlyBusinessListBase

End Interface



Public Interface IBudgetDetail
	Inherits IOthalaBusinessBase
	ReadOnly Property BudgetDetailID() As Integer
	Property BudgetID() As Integer
	Property PayrollCalendarID() As Integer
	Property BudgetCategoryID() As Integer
	Property BudgetedAmount() As Double
End Interface

Public Interface IReadOnlyBudgetDetail
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property BudgetDetailID() As Integer
	ReadOnly Property BudgetID() As Integer
	ReadOnly Property PayrollCalendarID() As Integer
	ReadOnly Property BudgetCategoryID() As Integer
	ReadOnly Property BudgetedAmount() As Double
End Interface

Public Interface IBudgetDetails
	Inherits IOthalaListBase
	ReadOnly Property BudgetID
	Sub SetBudgetID(iBudgetID As Integer)
End Interface

Public Interface IReadOnlyBudgetDetails
	Inherits IOthalaReadOnlyBusinessListBase
	ReadOnly Property BudgetID
	Sub SetBudgetID(iBudgetID As Integer)
End Interface



Public Interface IUserSecurityQuestion
	Inherits IOthalaBusinessBase
	ReadOnly Property UserSecurityQuestionID() As Integer
	Property UserAccountID() As Integer
	Property SecurityQuestionID() As Integer
	Property Answer() As String
End Interface

Public Interface IReadOnlyUserSecurityQuestion
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property UserSecurityQuestionID() As Integer
	ReadOnly Property UserAccountID() As Integer
	ReadOnly Property SecurityQuestionID() As Integer
	ReadOnly Property Answer() As String
End Interface

Public Interface IUserSecurityQuestions
	Inherits IOthalaListBase
	ReadOnly Property UserAccountID
	Sub SetUserAccountID(iUserAccountID As Integer)
End Interface

Public Interface IReadOnlyUserSecurityQuestions
	Inherits IOthalaReadOnlyBusinessListBase
	ReadOnly Property UserAccountID
	Sub SetUserAccountID(iUserAccountID As Integer)
End Interface


Public Interface IDirectDepositAccount
	Inherits IOthalaBusinessBase
	ReadOnly Property DirectDepositAccountID() As Integer
	Property PayrollAccountID() As Integer
	Property AccountID() As Integer
	Property Amount() As Double
End Interface

Public Interface IReadOnlyDirectDepositAccount
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property DirectDepositAccountID() As Integer
	ReadOnly Property PayrollAccountID() As Integer
	ReadOnly Property AccountID() As Integer
	ReadOnly Property Amount() As Double
End Interface

Public Interface IDirectDepositAccounts
	Inherits IOthalaListBase

End Interface

Public Interface IReadOnlyDirectDepositAccounts
	Inherits IOthalaReadOnlyBusinessListBase

End Interface



Public Interface IDirectDepositAccountDetail
	Inherits IOthalaBusinessBase
	ReadOnly Property DirectDepositAccountDetailID() As Integer
	Property AccountID() As Integer
	Property Amount() As Double
	Property DirectDepositAccountID() As Integer
End Interface

Public Interface IReadOnlyDirectDepositAccountDetail
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property DirectDepositAccountDetailID() As Integer
	ReadOnly Property AccountID() As Integer
	ReadOnly Property Amount() As Double
	ReadOnly Property DirectDepositAccountID() As Integer
End Interface

Public Interface IDirectDepositAccountDetails
	Inherits IOthalaListBase
	ReadOnly Property DirectDepositAccountID
	Sub SetDirectDepositAccountID(iDirectDepositAccountID As Integer)
End Interface

Public Interface IReadOnlyDirectDepositAccountDetails
	Inherits IOthalaReadOnlyBusinessListBase
	ReadOnly Property DirectDepositAccountID
	Sub SetDirectDepositAccountID(iDirectDepositAccountID As Integer)
End Interface



Public Interface ITransactionSchedule
	Inherits IOthalaBusinessBase
	ReadOnly Property TransactionScheduleID() As Integer
	Property CreditAccountID() As String
	Property DebitAccountID() As String
	Property TransactionAmount() As Double
	Property TransactionTypeID() As TransactionTypes
	Property ScheduleType() As ScheduleType
	Property ScheduleValue() As Integer
	ReadOnly Property NextScheduleDate() As Date
End Interface

Public Interface IReadOnlyTransactionSchedule
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property TransactionScheduleID() As Integer
	ReadOnly Property CreditAccountID() As String
	ReadOnly Property DebitAccountID() As String
	ReadOnly Property TransactionAmount() As Double
	ReadOnly Property TransactionTypeID() As TransactionTypes
	ReadOnly Property ScheduleType() As ScheduleType
	ReadOnly Property ScheduleValue() As Integer
	ReadOnly Property NextScheduleDate() As Date
End Interface

Public Interface ITransactionSchedules
	Inherits IOthalaListBase

End Interface

Public Interface IReadOnlyTransactionSchedules
	Inherits IOthalaReadOnlyBusinessListBase

End Interface



Public Interface IAccount
	Inherits IOthalaBusinessBase
	ReadOnly Property AccountID() As Integer
	Property EntityID() As Integer
	Property AccountNumber() As String
	Property AccountTypeID() As AccountTypes
	Property AccountOpenDate() As Date
	Property AccountCloseDate() As Date
	Property Note() As INote
	Property AccountName() As String
	Property AllocationAccountID() As Integer
	Property PaymentAmount() As Double
	Property CurrentReconcileBalance() As Double
	Property CurrentReconcileAvailableBalance() As Double
	Property AccountAPR() As Double
	ReadOnly Property AccountBalance As Double
	ReadOnly Property ReconciledBalance As Double
	ReadOnly Property OutstandingBalance As Double
	Property AccountStatus As AccountStatuses
	Property CreditLimit As Double

End Interface

Public Interface IReadOnlyAccount
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property AccountID() As Integer
	ReadOnly Property EntityID() As Integer
	ReadOnly Property AccountNumber() As String
	ReadOnly Property AccountTypeID() As AccountTypes
	ReadOnly Property AccountOpenDate() As Date
	ReadOnly Property AccountCloseDate() As Date
	ReadOnly Property Note() As IReadOnlyNote
	ReadOnly Property AccountName() As String
	ReadOnly Property AllocationAccountID() As Integer
	ReadOnly Property PaymentAmount() As Double
	ReadOnly Property CurrentReconcileBalance() As Double
	ReadOnly Property CurrentReconcileAvailableBalance() As Double
	ReadOnly Property AccountAPR() As Double
	ReadOnly Property AccountBalance As Double
	ReadOnly Property ReconciledBalance As Double
	ReadOnly Property OutstandingBalance As Double
	ReadOnly Property AccountStatus As AccountStatuses
	ReadOnly Property CreditLimit As Double
End Interface

Public Interface IAccounts
	Inherits IOthalaListBase

End Interface

Public Interface IReadOnlyAccounts
	Inherits IOthalaReadOnlyBusinessListBase

End Interface



Public Interface IAccountDetail
	Inherits IOthalaBusinessBase
	ReadOnly Property AccountDetailID() As Integer
	Property AccountID() As Integer
	Property TransactionDate() As Date
	Property CheckNumber() As Integer
	Property Description() As String
	Property TransactionType() As TransactionTypes
	Property BudgetCategory() As IBudgetCategory
	Property ReconcileCode() As ReconcileCode
	Property Note() As INote
	Property Amount() As Double
	Property InterestAmount() As Double


End Interface

Public Interface IReadOnlyAccountDetail
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property AccountDetailID() As Integer
	ReadOnly Property AccountID() As Integer
	ReadOnly Property TransactionDate() As Date
	ReadOnly Property CheckNumber() As Integer
	ReadOnly Property Description() As String
	ReadOnly Property TransactionType() As TransactionTypes
	ReadOnly Property BudgetCategory() As IReadOnlyBudgetCategory
	ReadOnly Property ReconcileCode() As ReconcileCode
	ReadOnly Property Note() As IReadOnlyNote
	ReadOnly Property Amount() As Double
	ReadOnly Property InterestAmount() As Double

End Interface

Public Interface IAccountDetails
	Inherits IOthalaListBase
	ReadOnly Property AccountID As Integer
	Sub SetAccountID(iAccountID As Integer)
End Interface

Public Interface IReadOnlyAccountDetails
	Inherits IOthalaReadOnlyBusinessListBase
	ReadOnly Property AccountID As Integer
	Sub SetAccountID(iAccountID As Integer)
End Interface



Public Interface IUserToken
	Inherits IOthalaBusinessBase
	ReadOnly Property UserTokenID() As Integer
	ReadOnly Property TokenDate() As Date
	ReadOnly Property UserAccountID() As Integer
	ReadOnly Property ExpiresDate() As Date
	ReadOnly Property SessionTimeout() As Integer
	ReadOnly Property IsExpired() As Boolean
	''' <summary>The subscriber (household) the token's user belongs to. Data reads are restricted to it.</summary>
	ReadOnly Property SubscriberID() As Integer
	''' <summary>True only for the internal system token (e.g. sign-up), which is not limited to one subscriber.</summary>
	ReadOnly Property IsAdmin() As Boolean
	Sub Renew()

End Interface



Public Interface IAllocationAccount
	Inherits IOthalaBusinessBase
	ReadOnly Property AllocationAccountID() As Integer
	Property BudgetCategoryID() As Integer
	Property AllocationAccountName() As String
	ReadOnly Property AllocationAccountBalance As Double
End Interface

Public Interface IReadOnlyAllocationAccount
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property AllocationAccountID() As Integer
	ReadOnly Property BudgetCategoryID() As Integer
	ReadOnly Property AllocationAccountName() As String
	ReadOnly Property AllocationAccountBalance As Double
End Interface

Public Interface IAllocationAccounts
	Inherits IOthalaListBase

End Interface

Public Interface IReadOnlyAllocationAccounts
	Inherits IOthalaReadOnlyBusinessListBase

End Interface



Public Interface IAllocationAccountDetail
	Inherits IOthalaBusinessBase
	ReadOnly Property AllocationAccountDetailID() As Integer
	Property AllocationAccountID() As Integer
	Property AllocationDate() As Date
	Property AllocationAmount() As Double
End Interface

Public Interface IReadOnlyAllocationAccountDetail
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property AllocationAccountDetailID() As Integer
	ReadOnly Property AllocationAccountID() As Integer
	ReadOnly Property AllocationDate() As Date
	ReadOnly Property AllocationAmount() As Double
End Interface

Public Interface IAllocationAccountDetails
	Inherits IOthalaListBase
	Property AllocationAccountID As Integer

End Interface

Public Interface IReadOnlyAllocationAccountDetails
	Inherits IOthalaReadOnlyBusinessListBase
	Property AllocationAccountID As Integer
End Interface



Public Interface IPayrollAccount
	Inherits IOthalaBusinessBase
	ReadOnly Property PayrollAccountID() As Integer
	Property PayrollSchedule() As IPayrollSchedule
	Property EmployeeID() As Integer
	Property BaseWage() As Double
	Property BaseWageType() As BaseWageTypes
	Property Exemptions() As Integer
End Interface

Public Interface IReadOnlyPayrollAccount
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property PayrollAccountID() As Integer
	ReadOnly Property PayrollSchedule() As IReadOnlyPayrollSchedule
	ReadOnly Property EmployeeID() As Integer
	ReadOnly Property BaseWage() As Double
	ReadOnly Property BaseWageType() As BaseWageTypes
	ReadOnly Property Exemptions() As Integer
End Interface

Public Interface IPayrollAccounts
	Inherits IOthalaListBase
End Interface

Public Interface IReadOnlyPayrollAccounts
	Inherits IOthalaReadOnlyBusinessListBase
End Interface



Public Interface IPayrollAccountDetail
	Inherits IOthalaBusinessBase
	ReadOnly Property PayrollAccountDetailID() As Integer
	Property PayrollAccountID() As Integer
	Property PayrollCalendarID() As Integer
	Property HoursWorked() As Integer
	Property Rate() As Double
	Property BaseWageTypeID() As BaseWageTypes
	Property GrossWages() As Double
	Property PreTaxDeductions() As Double
	Property AdjGrossWages() As Double
	Property Exemptions() As Double
	Property FedTax() As Double
	Property SSTax() As Double
	Property MedTax() As Double
	Property StateTax() As Double
	Property OtherTax() As Double
	Property OtherWithholding() As Double
	Property PayAdvance() As Double
	Property NetPay() As Double
End Interface

Public Interface IReadOnlyPayrollAccountDetail
	Inherits IOthalaReadOnlyBusinessBase
	ReadOnly Property PayrollAccountDetailID() As Integer
	ReadOnly Property PayrollAccountID() As Integer
	ReadOnly Property PayrollCalendarID() As Integer
	ReadOnly Property HoursWorked() As Integer
	ReadOnly Property Rate() As Double
	ReadOnly Property BaseWageTypeID() As BaseWageTypes
	ReadOnly Property GrossWages() As Double
	ReadOnly Property PreTaxDeductions() As Double
	ReadOnly Property AdjGrossWages() As Double
	ReadOnly Property Exemptions() As Double
	ReadOnly Property FedTax() As Double
	ReadOnly Property SSTax() As Double
	ReadOnly Property MedTax() As Double
	ReadOnly Property StateTax() As Double
	ReadOnly Property OtherTax() As Double
	ReadOnly Property OtherWithholding() As Double
	ReadOnly Property PayAdvance() As Double
	ReadOnly Property NetPay() As Double
End Interface

Public Interface IPayrollAccountDetails
	Inherits IOthalaListBase
	Property PayrollAccountID As Integer
End Interface

Public Interface IReadOnlyPayrollAccountDetails
	Inherits IOthalaReadOnlyBusinessListBase
	Property PayrollAccountID As Integer
End Interface

