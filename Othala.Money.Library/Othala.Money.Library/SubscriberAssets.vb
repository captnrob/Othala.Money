

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class SubscriberAssets
    Inherits Core.Library.OthalaBusinessListBase
    Implements ISubscriberAssets



    Private _UserID As Integer
    Private _TotalAssets

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _loadSpName = "SubscriberAssets_Get"
    End Sub

    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaBusinessBase
        Get
            Return CType(MyBase.Item(index), ISubscriberAsset)
        End Get
    End Property

    Public Overloads Overrides Sub DataSaved(ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then

            _TotalAssets = 0
            For Each r As DataRow In ds.Tables(0).Rows
                _TotalAssets += CType(r.Item("AssetValue"), Double)
                AddItem(New SubscriberAsset(r, _UserID))
            Next
        End If
    End Sub

    Public Overloads Overrides Sub DataSaved(dr As System.Data.IDataReader)
        Dim lr As SubscriberAsset
        Dim iRecordCount As Integer = 0
        _TotalAssets = 0
        While dr.Read
            If Me._id = 0 Then Me._id = dr.Item("SubscriberID")
            _TotalAssets += CType(dr.Item("AssetValue"), Double)
            lr = Me.FindByID(dr.Item("AssetID"))
            If lr IsNot Nothing Then
                lr.DataSaved(dr.Item("AssetID"))
            End If
            iRecordCount += 1
        End While
        Me._isDirty = False
        Me._isNew = False
        If iRecordCount = 0 Then
            Throw New Exception("Error in SubscriberAssets_DataSaved: No data returned")
        End If
    End Sub

    Public Overloads Overrides Sub LoadData(ds As System.Data.DataSet)
        Dim acct As SubscriberAsset
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then


            _TotalAssets = CType(ds.Tables(0).Rows(0).Item("TotalAssets"), Double)

            For Each dr As DataRow In ds.Tables(0).Rows
                acct = New SubscriberAsset(_UserID)
                acct.LoadData(dr)
                Me.AddItem(acct)
            Next
            'Else
            '    Throw New Exception("Error in SubscriberAssets_LoadData: No data to load.")
        End If
    End Sub


    ReadOnly Property TotalAssets() As Double Implements Interfaces.ISubscriberAssets.TotalAssets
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
    Public Overrides Sub AddItem(ByVal item As IOthalaBusinessBase)
        MyBase.AddItem(item)
        Me._TotalAssets += CType(item, ISubscriberAsset).AssetValue
    End Sub
    Public Overrides Sub DeleteList()
        MyBase.DeleteList()
        _TotalAssets = 0
    End Sub
    Public Overrides Sub ClearItems()
        MyBase.ClearItems()
        _TotalAssets = 0
    End Sub
    Public Overrides Sub RemoveItem(Item As Core.Interfaces.IOthalaBusinessBase)
        MyBase.RemoveItem(Item)
        _TotalAssets = _TotalAssets - CType(Item, ISubscriberAsset).AssetValue
    End Sub
    Public Overrides Sub RemoveItemAt(index As Integer)
        MyBase.RemoveItemAt(Index)

        _TotalAssets = _TotalAssets - CType(_businessList.Item(Index), ISubscriberAsset).AssetValue
    End Sub

End Class
