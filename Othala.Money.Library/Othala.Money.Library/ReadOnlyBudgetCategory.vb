

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyBudgetCategory
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyBudgetCategory



    Private _BudgetCategory As String
    Private _UserID As Integer


    Public Sub New(iUserId As Integer)
        MyBase.New()

        Me._loadSpName = "BudgetCategory_Get"

        _BudgetCategory = ""
        _UserID = iUserId

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()

        _BudgetCategory = ""
        _UserID = iUserId


        Me._loadSpName = "BudgetCategory_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _BudgetCategory = ""
        _UserID = iUserId

        Me._loadSpName = "BudgetCategory_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property BudgetCategoryID() As Integer Implements Interfaces.IReadOnlyBudgetCategory.BudgetCategoryID
        Get
            Return _id
        End Get
    End Property

    Public ReadOnly Property BudgetCategoryDesc() As String Implements Interfaces.IReadOnlyBudgetCategory.BudgetCategoryDesc
        Get
            Return _BudgetCategory
        End Get
    End Property


    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("BudgetCategoryId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("BudgetCategoryID")) Then _id = CType(dr.Item("BudgetCategoryID"), Integer)

        If Not IsDBNull(dr.Item("BudgetCategory")) Then _BudgetCategory = dr.Item("BudgetCategory").ToString



    End Sub


End Class
