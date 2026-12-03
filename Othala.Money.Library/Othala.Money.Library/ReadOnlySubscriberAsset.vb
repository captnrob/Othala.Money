

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlySubscriberAsset
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlySubscriberAsset



    Private _UserID As Integer
    Private _AssetValue As Double
    Private _AssetName As String


    Public Sub New(iUserId As Integer)
        MyBase.New()

        Me._loadSpName = "SubscriberAsset_Get"

        _UserID = iUserId
        _AssetValue = 0
        _AssetName = ""

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()

        _UserID = iUserId
        _AssetValue = 0
        _AssetName = ""


        Me._loadSpName = "SubscriberAsset_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _AssetValue = 0
        _AssetName = ""

        Me._loadSpName = "SubscriberAsset_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property AssetID() As Integer Implements Interfaces.IReadOnlySubscriberAsset.AssetID
        Get
            Return _id
        End Get
    End Property

    Public ReadOnly Property AssetValue() As Double Implements Interfaces.IReadOnlySubscriberAsset.AssetValue
        Get
            Return _AssetValue
        End Get
    End Property

    Public ReadOnly Property AssetName() As String Implements Interfaces.IReadOnlySubscriberAsset.AssetName
        Get
            Return _AssetName
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("AssetID")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("AssetID")) Then _id = CType(dr.Item("AssetID"), Integer)

        If Not IsDBNull(dr.Item("AssetValue")) Then _AssetValue = CType(dr.Item("AssetValue"), Double)

        If Not IsDBNull(dr.Item("AssetName")) Then _AssetName = dr.Item("AssetName").ToString



    End Sub


End Class
