

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class SubscriberAsset
    Inherits OthalaBusinessBase
    Implements ISubscriberAsset


    Public Enum enmFields

        AssetValue = 1
        AssetName = 2
        IsDeleted = 3

    End Enum
#Region "Private Members"
    Private _UserID As Integer
    Private _AssetValue As Double
    Private _AssetName As String

#End Region

#Region "Constructors"
    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        Initialize()
    End Sub

    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        Initialize()
        Me.LoadData(ds)
    End Sub

    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        Initialize()
        Me.LoadData(dr)
    End Sub
#End Region

#Region "Initialization"
    Private Sub Initialize()

        _AssetValue = 0
        _AssetName = ""


        Me._brokenRules.ClearRules()
        Me._createSpName = "SubscriberAsset_Create"
        Me._deleteSpName = "SubscriberAsset_Delete"
        Me._loadSpName = "SubscriberAsset_Get"
        Me._updateSpName = "SubscriberAsset_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("AssetValue", "Asset Value", Validation.ValidationRuleType.IsRequired)

        Me._brokenRules.AddRule("AssetName", "Asset NAme", Validation.ValidationRuleType.IsRequired)

        Me._brokenRules.AddRule("AssetName", "Asset NAme", Validation.ValidationRuleType.StringMustBeShorterThanX, 51)

        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()

        _brokenRules.CheckRules("AssetValue", _AssetValue)

        _brokenRules.CheckRules("AssetName", _AssetName)



    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property AssetID() As Integer Implements Interfaces.ISubscriberAsset.AssetID
        Get
            Return _id
        End Get
    End Property

    Public Property AssetValue() As Double Implements Interfaces.ISubscriberAsset.AssetValue
        Get
            Return _AssetValue
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _AssetValue <> value Then
                    Dim oldValue As String = _AssetValue
                    If Not Me.BeforeEdit("AssetValue", _AssetValue, value) Then
                        _AssetValue = value
                        Me._undoMgr.SetLastEdited(Me, SubscriberAsset.enmFields.AssetValue, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("AssetValue", oldValue, _AssetValue)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property AssetName() As String Implements Interfaces.ISubscriberAsset.AssetName
        Get
            Return _AssetName
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _AssetName <> value Then
                    Dim oldValue As String = _AssetName
                    If Not Me.BeforeEdit("AssetName", _AssetName, value) Then
                        _AssetName = value
                        Me._undoMgr.SetLastEdited(Me, SubscriberAsset.enmFields.AssetName, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("AssetName", oldValue, _AssetName)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property




    Public Overrides ReadOnly Property SaveParameters() As System.Collections.Generic.List(Of Othala.Core.Interfaces.IOthalaDataParameter)
        Get

            Dim lstParams As New List(Of IOthalaDataParameter)
            If Not Me.IsNew Then lstParams.Add(New Othala.Common.OthalaDataParameter("@ID", _id))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@AssetValue", _AssetValue))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@AssetName", _AssetName))



            Return lstParams
        End Get
    End Property
#End Region

#Region "Methods"
    Public Overloads Overrides Sub DataSaved(ByVal iId As Integer)
        If Me.IsNew Then
            _id = iId
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub DataSaved(ByVal dr As System.Data.DataRow)
        If Me.IsNew Then
            _id = CType(dr.Item("AssetID"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("AssetID")) Then _id = CType(dr.Item("AssetID"), Integer)

        If Not IsDBNull(dr.Item("AssetValue")) Then _AssetValue = CType(dr.Item("AssetValue"), Double)

        If Not IsDBNull(dr.Item("AssetName")) Then _AssetName = dr.Item("AssetName").ToString



        ValidateMe()
        Me._isDirty = False
        Me._isNew = False
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If _id = 0 Then
                    LoadData(dr)
                End If
            Next
            ValidateMe()
            Me._isDirty = False
            Me._isNew = False
        End If
    End Sub

    Public Overrides Sub Undo()
        Dim ur As UndoRecord = Nothing
        Dim LastChangeDate As Date = Date.MinValue
        Dim LastChangeUID As String = ""

        If Me._undoMgr.HasUndoItems Then
            ur = Me._undoMgr.GetLastChange
            LastChangeDate = ur.ChangeTime
            LastChangeUID = Me._undoMgr.GetLastChange.ChangedObjectUid
        End If

        If Me.IsParent Then
            'Get Most recent change to child objects
            For Each obj As IOthalaBusinessBase In Me._children
                If obj.LastChangedUID <> "" AndAlso Date.Compare(obj.LastChangedDate, LastChangeDate) > 0 Then
                    LastChangeUID = obj.LastChangedUID
                    LastChangeDate = obj.LastChangedDate
                End If
            Next

            'loop thru children again and call undo if any match the last changed UID
            For Each obj As IOthalaBusinessBase In Me._children
                If obj.Uid = LastChangeUID Then
                    obj.Undo()
                End If
            Next
        End If


        If ur IsNot Nothing AndAlso Me.Uid = LastChangeUID Then
            Me._undoMgr.StartUndo()

            Select Case ur.ChangedField


                Case Is = enmFields.AssetValue
                    Me.AssetValue = ur.OldValue

                Case Is = enmFields.AssetName
                    Me.AssetName = ur.OldValue



                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If

    End Sub
#End Region
End Class
