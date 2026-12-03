

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class ReadOnlyAllocationAccountDetails
    Inherits OthalaReadOnlyBusinessListBase
    Implements IReadOnlyAllocationAccountDetails

    Private _UserID As Integer
    Private _AllocationAccountID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _loadSpName = "AllocationAccountDetails_Get"
    End Sub

    Public Property AllocationAccountID() As Integer Implements IReadOnlyAllocationAccountDetails.AllocationAccountID
        Get
            Return _AllocationAccountID
        End Get
        Set(value As Integer)
            _AllocationAccountID = value
        End Set

    End Property

    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows

                Me._readOnlylist.Add(New ReadOnlyAllocationAccountDetail(dr, _UserID))
            Next
        End If
    End Sub


    Private Shared Function SortByID(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(x, Othala.Money.Interfaces.IReadOnlyAllocationAccountDetail).AllocationAccountDetailID.CompareTo(CType(y, Othala.Money.Interfaces.IReadOnlyAllocationAccountDetail).AllocationAccountDetailID)
    End Function

    Private Shared Function SortByIDDesc(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(y, Othala.Money.Interfaces.IReadOnlyAllocationAccountDetail).AllocationAccountDetailID.CompareTo(CType(x, Othala.Money.Interfaces.IReadOnlyAllocationAccountDetail).AllocationAccountDetailID)
    End Function



    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaReadOnlyBusinessBase
        Get
            Return CType(MyBase.Item(index), IReadOnlyAllocationAccountDetail)
        End Get
    End Property



    Public Overrides ReadOnly Property LoadParameters As System.Collections.Generic.List(Of Core.Interfaces.IOthalaDataParameter)
        Get
            Dim lstParams As New List(Of IOthalaDataParameter)


            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@AllocationAccountID", _AllocationAccountID))

            Return lstParams
        End Get
    End Property

End Class
