

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyTransactionSchedule
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyTransactionSchedule



    Private _UserID As Integer
    Private _CreditAccountID As String
    Private _DebitAccountID As String
    Private _TransactionAmount As Double
    Private _TransactionTypeID As TransactionTypes
    Private _ScheduleType As ScheduleType
    Private _ScheduleValue As Integer
    Private _NextScheduleDate As Date


    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId

        Me._loadSpName = "TransactionSchedule_Get"


        _CreditAccountID = ""
        _DebitAccountID = ""
        _TransactionAmount = 0
        _TransactionTypeID = TransactionTypes.Debit
        _ScheduleType = Interfaces.ScheduleType.Monthly
        _ScheduleValue = 0
        _NextScheduleDate = Date.MinValue

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId


        _CreditAccountID = ""
        _DebitAccountID = ""
        _TransactionAmount = 0
        _TransactionTypeID = TransactionTypes.Debit
        _ScheduleType = Interfaces.ScheduleType.Monthly
        _ScheduleValue = 0
        _NextScheduleDate = Date.MinValue


        Me._loadSpName = "TransactionSchedule_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()

        _UserID = iUserId
        _CreditAccountID = ""
        _DebitAccountID = ""
        _TransactionAmount = 0
        _TransactionTypeID = TransactionTypes.Debit
        _ScheduleType = Interfaces.ScheduleType.Monthly
        _ScheduleValue = 0
        _NextScheduleDate = Date.MinValue

        Me._loadSpName = "TransactionSchedule_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property TransactionScheduleID() As Integer Implements Interfaces.IReadOnlyTransactionSchedule.TransactionScheduleID
        Get
            Return _id
        End Get
    End Property


    Public ReadOnly Property CreditAccountID() As String Implements Interfaces.IReadOnlyTransactionSchedule.CreditAccountID
        Get
            Return _CreditAccountID
        End Get
    End Property

    Public ReadOnly Property DebitAccountID() As String Implements Interfaces.IReadOnlyTransactionSchedule.DebitAccountID
        Get
            Return _DebitAccountID
        End Get
    End Property

    Public ReadOnly Property TransactionAmount() As Double Implements Interfaces.IReadOnlyTransactionSchedule.TransactionAmount
        Get
            Return _TransactionAmount
        End Get
    End Property

    Public ReadOnly Property TransactionTypeID() As TransactionTypes Implements Interfaces.IReadOnlyTransactionSchedule.TransactionTypeID
        Get
            Return _TransactionTypeID
        End Get
    End Property

    Public ReadOnly Property ScheduleType() As ScheduleType Implements Interfaces.IReadOnlyTransactionSchedule.ScheduleType
        Get
            Return _ScheduleType
        End Get
    End Property

    Public ReadOnly Property ScheduleValue() As Integer Implements Interfaces.IReadOnlyTransactionSchedule.ScheduleValue
        Get
            Return _ScheduleValue
        End Get
    End Property

    Public ReadOnly Property NextScheduleDate() As Date Implements Interfaces.IReadOnlyTransactionSchedule.NextScheduleDate
        Get
            Return _NextScheduleDate
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("TransactionScheduleId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("TransactionScheduleID")) Then _id = CType(dr.Item("TransactionScheduleID"), Integer)

        If Not IsDBNull(dr.Item("CreditAccountID")) Then _CreditAccountID = dr.Item("CreditAccountID").ToString

        If Not IsDBNull(dr.Item("DebitAccountID")) Then _DebitAccountID = dr.Item("DebitAccountID").ToString

        If Not IsDBNull(dr.Item("TransactionAmount")) Then _TransactionAmount = CType(dr.Item("TransactionAmount"), Double)

        If Not IsDBNull(dr.Item("TransactionTypeID")) Then _TransactionTypeID = CType(dr.Item("TransactionTypeID"), TransactionTypes)

        If Not IsDBNull(dr.Item("ScheduleTypeID")) Then _ScheduleType = CType(dr.Item("ScheduleTypeID"), ScheduleType)

        If Not IsDBNull(dr.Item("ScheduleValue")) Then _ScheduleValue = CType(dr.Item("ScheduleValue"), Integer)

        If Not IsDBNull(dr.Item("NextScheduleDate")) Then _NextScheduleDate = CType(dr.Item("NextScheduleDate"), Date)



    End Sub


End Class
