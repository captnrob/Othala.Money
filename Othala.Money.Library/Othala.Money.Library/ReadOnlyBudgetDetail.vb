

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyBudgetDetail
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyBudgetDetail



    Private _BudgetID As Integer
    Private _UserID As Integer
    Private _PayrollCalendarID As Integer
    Private _BudgetCategoryID As Integer
    Private _BudgetedAmount As Double


    Public Sub New(iUserId As Integer)
        MyBase.New()

        Me._loadSpName = "BudgetDetail_Get"

        _BudgetID = 0
        _UserID = iUserId
        _PayrollCalendarID = 0
        _BudgetCategoryID = 0
        _BudgetedAmount = 0

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()

        _BudgetID = 0
        _UserID = iUserId
        _PayrollCalendarID = 0
        _BudgetCategoryID = 0
        _BudgetedAmount = 0


        Me._loadSpName = "BudgetDetail_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _BudgetID = 0
        _UserID = iUserId
        _PayrollCalendarID = 0
        _BudgetCategoryID = 0
        _BudgetedAmount = 0

        Me._loadSpName = "BudgetDetail_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property BudgetDetailID() As Integer Implements Interfaces.IReadOnlyBudgetDetail.BudgetDetailID
        Get
            Return _id
        End Get
    End Property

    Public ReadOnly Property BudgetID() As Integer Implements Interfaces.IReadOnlyBudgetDetail.BudgetID
        Get
            Return _BudgetID
        End Get
    End Property

    Public ReadOnly Property PayrollCalendarID() As Integer Implements Interfaces.IReadOnlyBudgetDetail.PayrollCalendarID
        Get
            Return _PayrollCalendarID
        End Get
    End Property

    Public ReadOnly Property BudgetCategoryID() As Integer Implements Interfaces.IReadOnlyBudgetDetail.BudgetCategoryID
        Get
            Return _BudgetCategoryID
        End Get
    End Property

    Public ReadOnly Property BudgetedAmount() As Double Implements Interfaces.IReadOnlyBudgetDetail.BudgetedAmount
        Get
            Return _BudgetedAmount
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("BudgetDetailId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("BudgetDetailID")) Then _id = CType(dr.Item("BudgetDetailID"), Integer)

        If Not IsDBNull(dr.Item("BudgetID")) Then _BudgetID = CType(dr.Item("BudgetID"), Integer)

        If Not IsDBNull(dr.Item("PayrollCalendarID")) Then _PayrollCalendarID = CType(dr.Item("PayrollCalendarID"), Integer)

        If Not IsDBNull(dr.Item("BudgetCategoryID")) Then _BudgetCategoryID = CType(dr.Item("BudgetCategoryID"), Integer)

        If Not IsDBNull(dr.Item("BudgetedAmount")) Then _BudgetedAmount = CType(dr.Item("BudgetedAmount"), Double)



    End Sub


End Class
