

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyDirectDepositAccount
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyDirectDepositAccount



    Private _UserID As Integer
    Private _PayrollAccountID As Integer
    Private _AccountID As Integer
    Private _Amount As Double


    Public Sub New(iUserId As Integer)
        MyBase.New()

        Me._loadSpName = "DirectDepositAccount_Get"

        _UserID = iUserId
        _PayrollAccountID = 0
        _AccountID = 0
        _Amount = 0

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()

        _UserID = iUserId
        _PayrollAccountID = 0
        _AccountID = 0
        _Amount = 0


        Me._loadSpName = "DirectDepositAccount_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _PayrollAccountID = 0
        _AccountID = 0
        _Amount = 0

        Me._loadSpName = "DirectDepositAccount_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property DirectDepositAccountID() As Integer Implements Interfaces.IReadOnlyDirectDepositAccount.DirectDepositAccountID
        Get
            Return _id
        End Get
    End Property



    Public ReadOnly Property PayrollAccountID() As Integer Implements Interfaces.IReadOnlyDirectDepositAccount.PayrollAccountID
        Get
            Return _PayrollAccountID
        End Get
    End Property

    Public ReadOnly Property AccountID() As Integer Implements Interfaces.IReadOnlyDirectDepositAccount.AccountID
        Get
            Return _AccountID
        End Get
    End Property

    Public ReadOnly Property Amount() As Double Implements Interfaces.IReadOnlyDirectDepositAccount.Amount
        Get
            Return _Amount
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("DirectDepositAccountId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("DirectDepositAccountID")) Then _id = CType(dr.Item("DirectDepositAccountID"), Integer)

        If Not IsDBNull(dr.Item("PayrollAccountID")) Then _PayrollAccountID = CType(dr.Item("PayrollAccountID"), Integer)

        If Not IsDBNull(dr.Item("AccountID")) Then _AccountID = CType(dr.Item("AccountID"), Integer)

        If Not IsDBNull(dr.Item("Amount")) Then _Amount = CType(dr.Item("Amount"), Double)





    End Sub


End Class
