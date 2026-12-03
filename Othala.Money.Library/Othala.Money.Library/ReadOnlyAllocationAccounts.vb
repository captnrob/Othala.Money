

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class ReadOnlyAllocationAccounts
    Inherits OthalaReadOnlyBusinessListBase
    Implements IReadOnlyAllocationAccounts

    Private _UserID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _loadSpName = "AllocationAccounts_Get"
    End Sub



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows

                Me._readOnlylist.Add(New ReadOnlyAllocationAccount(dr, _UserID))
            Next
        End If
    End Sub


    Private Shared Function SortByID(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(x, Othala.Money.Interfaces.IReadOnlyAllocationAccount).AllocationAccountID.CompareTo(CType(y, Othala.Money.Interfaces.IReadOnlyAllocationAccount).AllocationAccountID)
    End Function

    Private Shared Function SortByIDDesc(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(y, Othala.Money.Interfaces.IReadOnlyAllocationAccount).AllocationAccountID.CompareTo(CType(x, Othala.Money.Interfaces.IReadOnlyAllocationAccount).AllocationAccountID)
    End Function



    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaReadOnlyBusinessBase
        Get
            Return CType(MyBase.Item(index), IReadOnlyAllocationAccount)
        End Get
    End Property



    Public Overrides ReadOnly Property LoadParameters As System.Collections.Generic.List(Of Core.Interfaces.IOthalaDataParameter)
        Get
            Dim lstParams As New List(Of IOthalaDataParameter)

            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))



            Return lstParams
        End Get
    End Property

End Class
