

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyDirectDepositAccountDetail
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyDirectDepositAccountDetail



    Private _UserID As Integer
    Private _AccountID As Integer
    Private _Amount As Double
    Private _DirectDepositAccountID As Integer


    Public Sub New(iUserId As Integer)
        MyBase.New()

        Me._loadSpName = "DirectDepositAccountDetail_Get"

        _UserID = iUserId
        _AccountID = 0
        _Amount = 0
        _DirectDepositAccountID = 0

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()

        _UserID = iUserId
        _AccountID = 0
        _Amount = 0
        _DirectDepositAccountID = 0


        Me._loadSpName = "DirectDepositAccountDetail_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _AccountID = 0
        _Amount = 0
        _DirectDepositAccountID = 0

        Me._loadSpName = "DirectDepositAccountDetail_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property DirectDepositAccountDetailID() As Integer Implements Interfaces.IReadOnlyDirectDepositAccountDetail.DirectDepositAccountDetailID
        Get
            Return _id
        End Get
    End Property

    Public ReadOnly Property AccountID() As Integer Implements Interfaces.IReadOnlyDirectDepositAccountDetail.AccountID
        Get
            Return _AccountID
        End Get
    End Property

    Public ReadOnly Property Amount() As Double Implements Interfaces.IReadOnlyDirectDepositAccountDetail.Amount
        Get
            Return _Amount
        End Get
    End Property

    Public ReadOnly Property DirectDepositAccountID() As Integer Implements Interfaces.IReadOnlyDirectDepositAccountDetail.DirectDepositAccountID
        Get
            Return _DirectDepositAccountID
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("DirectDepositAccountDetailId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("DirectDepositAccountDetailID")) Then _id = CType(dr.Item("DirectDepositAccountDetailID"), Integer)

        If Not IsDBNull(dr.Item("AccountID")) Then _AccountID = CType(dr.Item("AccountID"), Integer)

        If Not IsDBNull(dr.Item("Amount")) Then _Amount = CType(dr.Item("Amount"), Double)

        If Not IsDBNull(dr.Item("DirectDepositAccountID")) Then _DirectDepositAccountID = CType(dr.Item("DirectDepositAccountID"), Integer)

    End Sub


End Class
