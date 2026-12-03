

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyBudget
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyBudget



    Private _UserID As Integer
    Private _BudgetName As String
    Private _IsDefault As Boolean


    Public Sub New(iUserId As Integer)
        MyBase.New()

        Me._loadSpName = "Budget_Get"

        _UserID = iUserId
        _BudgetName = ""
        _IsDefault = False

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()

        _UserID = iUserId
        _BudgetName = ""
        _IsDefault = False


        Me._loadSpName = "Budget_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _BudgetName = ""
        _IsDefault = False

        Me._loadSpName = "Budget_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property BudgetID() As Integer Implements Interfaces.IReadOnlyBudget.BudgetID
        Get
            Return _id
        End Get
    End Property


    Public ReadOnly Property BudgetName() As String Implements Interfaces.IReadOnlyBudget.BudgetName
        Get
            Return _BudgetName
        End Get
    End Property

    Public ReadOnly Property IsDefault() As Boolean Implements Interfaces.IReadOnlyBudget.IsDefault
        Get
            Return _IsDefault
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("BudgetId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("BudgetID")) Then _id = CType(dr.Item("BudgetID"), Integer)

        If Not IsDBNull(dr.Item("BudgetName")) Then _BudgetName = dr.Item("BudgetName").ToString

        If Not IsDBNull(dr.Item("IsDefault")) Then _IsDefault = (CType(dr.Item("IsDefault"), Integer) = 1)



    End Sub


End Class
