

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class Address
    Inherits OthalaBusinessBase
    Implements IAddress


    Public Enum enmFields
        AddressStreet1 = 0
        AddressStreet2 = 1
        AddressCity = 2
        AddressState = 3
        AddressZip = 4
        IsDeleted = 5

    End Enum
#Region "Private Members"
    Private _AddressStreet1 As String
    Private _AddressStreet2 As String
    Private _AddressCity As String
    Private _AddressState As String
    Private _AddressZip As String
    Private _DoNotDelete As Boolean
    Private _UserID As Integer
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
        _AddressStreet1 = ""
        _AddressStreet2 = ""
        _AddressCity = ""
        _AddressState = ""
        _AddressZip = ""
        _DoNotDelete = False


        Me._brokenRules.ClearRules()
        Me._createSpName = "Address_Create"
        Me._deleteSpName = "Address_Delete"
        Me._loadSpName = "Address_Get"
        Me._updateSpName = "Address_Update"
        Me._validateSpName = ""


        Me._brokenRules.AddRule("AddressState", "State", Validation.ValidationRuleType.StringLengthMustBeEqualTo, 2)
        Me._brokenRules.AddRule("AddressZip", "Zip Code", Validation.ValidationRuleType.MustBeValidZipCode, 5)

        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()
        _brokenRules.CheckRules("AddressState", _AddressState)
        _brokenRules.CheckRules("AddressZip", _AddressZip)
    End Sub
#End Region

#Region "Property Declarations"
    Public Property AddressStreet1() As String Implements Interfaces.IAddress.AddressStreet1
        Get
            Return _AddressStreet1
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _AddressStreet1 <> value Then
                    Dim oldValue As String = _AddressStreet1
                    If Not Me.BeforeEdit("AddressStreet1", _AddressStreet1, value) Then
                        _AddressStreet1 = value
                        Me._undoMgr.SetLastEdited(Me, Address.enmFields.AddressStreet1, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("AddressStreet1", oldValue, _AddressStreet1)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property AddressStreet2() As String Implements Interfaces.IAddress.AddressStreet2
        Get
            Return _AddressStreet2
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _AddressStreet2 <> value Then
                    Dim oldValue As String = _AddressStreet2
                    If Not Me.BeforeEdit("AddressStreet2", _AddressStreet2, value) Then
                        _AddressStreet2 = value
                        Me._undoMgr.SetLastEdited(Me, Address.enmFields.AddressStreet2, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("AddressStreet2", oldValue, _AddressStreet2)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property AddressCity() As String Implements Interfaces.IAddress.AddressCity
        Get
            Return _AddressCity
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _AddressCity <> value Then
                    Dim oldValue As String = _AddressCity
                    If Not Me.BeforeEdit("AddressCity", _AddressCity, value) Then
                        _AddressCity = value
                        Me._undoMgr.SetLastEdited(Me, Address.enmFields.AddressCity, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("AddressCity", oldValue, _AddressCity)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property AddressState() As String Implements Interfaces.IAddress.AddressState
        Get
            Return _AddressState
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _AddressState <> value Then
                    Dim oldValue As String = _AddressState
                    If Not Me.BeforeEdit("AddressState", _AddressState, value) Then
                        _AddressState = value
                        Me._undoMgr.SetLastEdited(Me, Address.enmFields.AddressState, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("AddressState", oldValue, _AddressState)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property AddressZip() As String Implements Interfaces.IAddress.AddressZip
        Get
            Return _AddressZip
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _AddressZip <> value Then
                    Dim oldValue As String = _AddressZip
                    If Not Me.BeforeEdit("AddressZip", _AddressZip, value) Then
                        _AddressZip = value
                        Me._undoMgr.SetLastEdited(Me, Address.enmFields.AddressZip, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("AddressZip", oldValue, _AddressZip)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property DoNotDelete() As Boolean Implements Interfaces.IAddress.DoNotDelete

        Get
            Return _DoNotDelete
        End Get
        Set(ByVal value As Boolean)
            If Not Me._isDeleted Then
                If _DoNotDelete <> value Then
                    Dim oldValue As String = _DoNotDelete
                    If Not Me.BeforeEdit("DoNotDelete", _DoNotDelete, value) Then
                        _DoNotDelete = value

                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("DoNotDelete", oldValue, _DoNotDelete)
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
            lstParams.Add(New Othala.Common.OthalaDataParameter("@AddressStreet1", _AddressStreet1))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@AddressStreet2", _AddressStreet2))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@AddressCity", _AddressCity))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@AddressState", _AddressState))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@AddressZip", _AddressZip))
            If _DoNotDelete Then
                lstParams.Add(New Othala.Common.OthalaDataParameter("@DoNotDelete", 1))
            End If

            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))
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
            _id = CType(dr.Item("AddressId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("AddressID")) Then _id = dr.Item("AddressID").ToString
        If Not IsDBNull(dr.Item("AddressStreet1")) Then _AddressStreet1 = dr.Item("AddressStreet1").ToString
        If Not IsDBNull(dr.Item("AddressStreet2")) Then _AddressStreet2 = dr.Item("AddressStreet2").ToString
        If Not IsDBNull(dr.Item("AddressCity")) Then _AddressCity = dr.Item("AddressCity").ToString
        If Not IsDBNull(dr.Item("AddressState")) Then _AddressState = dr.Item("AddressState").ToString
        If Not IsDBNull(dr.Item("AddressZip")) Then _AddressZip = dr.Item("AddressZip").ToString
        If Not IsDBNull(dr.Item("DoNotDelete")) Then _DoNotDelete = (dr.Item("DoNotDelete") = 1)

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
        If Me._undoMgr.HasUndoItems Then
            Dim ur As UndoRecord = Me._undoMgr.GetLastChange()
            If ur IsNot Nothing AndAlso Me.Uid = ur.ChangedObjectUid Then
                Me._undoMgr.StartUndo()
                Select Case ur.ChangedField

                    Case Is = enmFields.AddressStreet1
                        Me.AddressStreet1 = ur.OldValue

                    Case Is = enmFields.AddressStreet2
                        Me.AddressStreet2 = ur.OldValue

                    Case Is = enmFields.AddressCity
                        Me.AddressCity = ur.OldValue

                    Case Is = enmFields.AddressState
                        Me.AddressState = ur.OldValue

                    Case Is = enmFields.AddressZip
                        Me.AddressZip = ur.OldValue



                    Case Is = Address.enmFields.IsDeleted
                        Me._isDeleted = ur.OldValue
                End Select
                ValidateMe()
                Me._undoMgr.FinishUndo()
            End If
        End If
    End Sub
#End Region
End Class
