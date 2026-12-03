

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class ReadOnlySubscriberAssets
    Inherits OthalaReadOnlyBusinessListBase
    Implements IReadOnlySubscriberAssets

    Private _UserID As Integer
    Private _TotalAssets As Double

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _loadSpName = "SubscriberAssets_Get"
        _UserID = iUserId
        _TotalAssets = 0
    End Sub



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

            _TotalAssets = CType(ds.Tables(0).Rows(0).Item("TotalAssets"), Double)

            For Each dr As DataRow In ds.Tables(0).Rows

                Me._readOnlylist.Add(New ReadOnlySubscriberAsset(dr, _UserID))
            Next
        End If
    End Sub


    Private Shared Function SortByID(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(x, Othala.Money.Interfaces.IReadOnlySubscriberAsset).AssetID.CompareTo(CType(y, Othala.Money.Interfaces.IReadOnlySubscriberAsset).AssetID)
    End Function

    Private Shared Function SortByIDDesc(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(y, Othala.Money.Interfaces.IReadOnlySubscriberAsset).AssetID.CompareTo(CType(x, Othala.Money.Interfaces.IReadOnlySubscriberAsset).AssetID)
    End Function



    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaReadOnlyBusinessBase
        Get
            Return CType(MyBase.Item(index), IReadOnlySubscriberAsset)
        End Get
    End Property




    ReadOnly Property TotalAssets() As Double Implements Interfaces.IReadOnlySubscriberAssets.TotalAssets
        Get
            Return _TotalAssets
        End Get
    End Property

    Public Overrides ReadOnly Property LoadParameters As System.Collections.Generic.List(Of Core.Interfaces.IOthalaDataParameter)
        Get
            Dim lstParams As New List(Of IOthalaDataParameter)

            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))



            Return lstParams
        End Get
    End Property

    Public Overrides Sub AddItem(ByVal item As IOthalaReadOnlyBusinessBase)
        MyBase.AddItem(item)
        Me._TotalAssets += CType(item, IReadOnlySubscriberAsset).AssetValue
    End Sub

    Public Overrides Sub ClearItems()
        MyBase.ClearItems()
        _TotalAssets = 0
    End Sub
    Public Overrides Sub RemoveItem(Item As Core.Interfaces.IOthalaReadOnlyBusinessBase)
        MyBase.RemoveItem(Item)
        _TotalAssets = _TotalAssets - CType(Item, IReadOnlySubscriberAsset).AssetValue
    End Sub
    Public Overrides Sub RemoveItemAt(index As Integer)
        MyBase.RemoveItemAt(Index)

        _TotalAssets = _TotalAssets - CType(_readOnlylist.Item(Index), IReadOnlySubscriberAsset).AssetValue
    End Sub
End Class
