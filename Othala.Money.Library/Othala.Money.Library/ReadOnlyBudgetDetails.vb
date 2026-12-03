

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class ReadOnlyBudgetDetails
    Inherits OthalaReadOnlyBusinessListBase
    Implements IReadOnlyBudgetDetails

    Private _BudgetID As Integer
    Private _UserID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _loadSpName = "BudgetDetails_Get"
    End Sub



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows

                Me._readOnlylist.Add(New ReadOnlyBudgetDetail(dr, _UserID))
            Next
        End If
    End Sub


    Private Shared Function SortByID(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(x, Othala.Money.Interfaces.IReadOnlyBudgetDetail).BudgetDetailID.CompareTo(CType(y, Othala.Money.Interfaces.IReadOnlyBudgetDetail).BudgetDetailID)
    End Function

    Private Shared Function SortByIDDesc(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(y, Othala.Money.Interfaces.IReadOnlyBudgetDetail).BudgetDetailID.CompareTo(CType(x, Othala.Money.Interfaces.IReadOnlyBudgetDetail).BudgetDetailID)
    End Function



    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaReadOnlyBusinessBase
        Get
            Return CType(MyBase.Item(index), IReadOnlyBudgetDetail)
        End Get
    End Property


    Public Sub SetBudgetID(iBudgetID As Integer) Implements Interfaces.IReadOnlyBudgetDetails.SetBudgetID
        _BudgetID = iBudgetID
    End Sub

    Public ReadOnly Property BudgetID As Object Implements Interfaces.IReadOnlyBudgetDetails.BudgetID
        Get
            Return _BudgetID
        End Get
    End Property
    Public Overrides ReadOnly Property LoadParameters As System.Collections.Generic.List(Of Core.Interfaces.IOthalaDataParameter)
        Get
            Dim lstParams As New List(Of IOthalaDataParameter)

            lstParams.Add(New Othala.Common.OthalaDataParameter("@BudgetID", _BudgetID))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))



            Return lstParams
        End Get
    End Property

End Class
