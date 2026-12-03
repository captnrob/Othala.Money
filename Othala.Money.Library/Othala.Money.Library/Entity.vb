

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class Entity
    Inherits OthalaBusinessBase
    Implements IEntity


    Public Enum enmFields
        EntityName = 0
        EntityPhone = 1
        EntityURL = 2
        EntityType = 3
        RoutingNumber = 4
        EntityFax = 5
        ContactEmail = 6
        SubscriberID = 7
        IsDeleted = 8

    End Enum
#Region "Private Members"

    Private _EntityName As String
    Private _EntityPhone As String
    Private _EntityURL As String
    Private _EntityType As EntityTypes
    Private _Note As INote
    Private _RoutingNumber As String
    Private _Address As IAddress
    Private _EntityFax As String
    Private _ContactEmail As String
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

        _EntityName = ""
        _EntityPhone = ""
        _EntityURL = ""
        _EntityType = Interfaces.EntityTypes.Other
        _Note = New Note(_UserID)
        _children.Add(_Note)
        _RoutingNumber = ""
        _Address = New Address(_UserID)
        _children.Add(_Address)
        _EntityFax = ""
        _ContactEmail = ""


        Me._brokenRules.ClearRules()
        Me._createSpName = "Entity_Create"
        Me._deleteSpName = "Entity_Delete"
        Me._loadSpName = "Entity_Get"
        Me._updateSpName = "Entity_Update"
        Me._validateSpName = ""



        Me._brokenRules.AddRule("EntityName", "Entity Name", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("EntityPhone", "Entity Phone", Validation.ValidationRuleType.MustBeValidPhone)
        Me._brokenRules.AddRule("EntityURL", "Entity URL", Validation.ValidationRuleType.MustBeValidUrl)
        Me._brokenRules.AddRule("EntityType", "Entity Type", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("RoutingNumber", "RoutingNumber", Validation.ValidationRuleType.MustbeValidRoutingNumber)
        Me._brokenRules.AddRule("EntityFax", "Fax Number", Validation.ValidationRuleType.MustBeValidPhone)
        Me._brokenRules.AddRule("ContactEmail", "Email Address", Validation.ValidationRuleType.MustbeValidEmail)


        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()
        _brokenRules.CheckRules("EntityName", _EntityName)
        _brokenRules.CheckRules("EntityPhone", _EntityPhone)
        _brokenRules.CheckRules("EntityURL", _EntityURL)
        _brokenRules.CheckRules("EntityType", _EntityType)
        _brokenRules.CheckRules("RoutingNumber", _RoutingNumber)
        _brokenRules.CheckRules("EntityFax", _EntityFax)
        _brokenRules.CheckRules("ContactEmail", _ContactEmail)

    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property EntityID() As Integer Implements Interfaces.IEntity.EntityID
        Get
            Return _id
        End Get
    End Property

    Public Property EntityName() As String Implements Interfaces.IEntity.EntityName
        Get
            Return _EntityName
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _EntityName <> value Then
                    Dim oldValue As String = _EntityName
                    If Not Me.BeforeEdit("EntityName", _EntityName, value) Then
                        _EntityName = value
                        Me._undoMgr.SetLastEdited(Me, Entity.enmFields.EntityName, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("EntityName", oldValue, _EntityName)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property EntityPhone() As String Implements Interfaces.IEntity.EntityPhone
        Get
            Return _EntityPhone
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _EntityPhone <> value Then
                    Dim oldValue As String = _EntityPhone
                    If Not Me.BeforeEdit("EntityPhone", _EntityPhone, value) Then
                        _EntityPhone = value
                        Me._undoMgr.SetLastEdited(Me, Entity.enmFields.EntityPhone, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("EntityPhone", oldValue, _EntityPhone)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property EntityURL() As String Implements Interfaces.IEntity.EntityURL
        Get
            Return _EntityURL
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _EntityURL <> value Then
                    Dim oldValue As String = _EntityURL
                    If Not Me.BeforeEdit("EntityURL", _EntityURL, value) Then
                        _EntityURL = value
                        Me._undoMgr.SetLastEdited(Me, Entity.enmFields.EntityURL, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("EntityURL", oldValue, _EntityURL)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property EntityType() As EntityTypes Implements Interfaces.IEntity.EntityType
        Get
            Return _EntityType
        End Get
        Set(ByVal value As EntityTypes)
            If Not Me._isDeleted Then
                If _EntityType <> value Then
                    Dim oldValue As String = _EntityType
                    If Not Me.BeforeEdit("EntityType", _EntityType, value) Then
                        _EntityType = value
                        Me._undoMgr.SetLastEdited(Me, Entity.enmFields.EntityType, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("EntityType", oldValue, _EntityType)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public ReadOnly Property Note() As INote Implements Interfaces.IEntity.Note
        Get
            Return _Note
        End Get
    End Property

    Public Property RoutingNumber() As String Implements Interfaces.IEntity.RoutingNumber
        Get
            Return _RoutingNumber
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _RoutingNumber <> value Then
                    Dim oldValue As String = _RoutingNumber
                    If Not Me.BeforeEdit("RoutingNumber", _RoutingNumber, value) Then
                        _RoutingNumber = value
                        Me._undoMgr.SetLastEdited(Me, Entity.enmFields.RoutingNumber, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("RoutingNumber", oldValue, _RoutingNumber)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public ReadOnly Property Address() As IAddress Implements Interfaces.IEntity.Address
        Get
            Return _Address
        End Get
    End Property

    Public Property EntityFax() As String Implements Interfaces.IEntity.EntityFax
        Get
            Return _EntityFax
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _EntityFax <> value Then
                    Dim oldValue As String = _EntityFax
                    If Not Me.BeforeEdit("EntityFax", _EntityFax, value) Then
                        _EntityFax = value
                        Me._undoMgr.SetLastEdited(Me, Entity.enmFields.EntityFax, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("EntityFax", oldValue, _EntityFax)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property ContactEmail() As String Implements Interfaces.IEntity.ContactEmail
        Get
            Return _ContactEmail
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _ContactEmail <> value Then
                    Dim oldValue As String = _ContactEmail
                    If Not Me.BeforeEdit("ContactEmail", _ContactEmail, value) Then
                        _ContactEmail = value
                        Me._undoMgr.SetLastEdited(Me, Entity.enmFields.ContactEmail, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("ContactEmail", oldValue, _ContactEmail)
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
            lstParams.Add(New Othala.Common.OthalaDataParameter("@EntityName", _EntityName))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@EntityPhone", _EntityPhone))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@EntityURL", _EntityURL))
            If _Note.Id > 0 Then lstParams.Add(New Othala.Common.OthalaDataParameter("@NoteID", _Note.Id))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@EntityTypeID", _EntityType))
            If _Address.Id > 0 Then lstParams.Add(New Othala.Common.OthalaDataParameter("@AddressID", _Address.Id))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@RoutingNumber", _RoutingNumber))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@EntityFax", _EntityFax))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@ContactEmail", _ContactEmail))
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
            _id = CType(dr.Item("EntityId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("EntityID")) Then _id = CType(dr.Item("EntityID"), Integer)
        If Not IsDBNull(dr.Item("EntityName")) Then _EntityName = dr.Item("EntityName").ToString
        If Not IsDBNull(dr.Item("EntityPhone")) Then _EntityPhone = dr.Item("EntityPhone").ToString
        If Not IsDBNull(dr.Item("EntityURL")) Then _EntityURL = dr.Item("EntityURL").ToString
        If Not IsDBNull(dr.Item("EntityTypeID")) Then _EntityType = CType(dr.Item("EntityTypeID"), EntityTypes)
        Me._Note.LoadData(dr)
        If Not IsDBNull(dr.Item("RoutingNumber")) Then _RoutingNumber = dr.Item("RoutingNumber").ToString
        Me._Address.LoadData(dr)
        If Not IsDBNull(dr.Item("FaxNumber")) Then _EntityFax = dr.Item("FaxNumber").ToString
        If Not IsDBNull(dr.Item("ContactEmail")) Then _ContactEmail = dr.Item("ContactEmail").ToString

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

            'loop thru children again
            For Each obj As IOthalaBusinessBase In Me._children
                If obj.Uid = LastChangeUID Then
                    obj.Undo()
                End If
            Next
        End If


        If ur IsNot Nothing AndAlso Me.Uid = LastChangeUID Then
            Me._undoMgr.StartUndo()
            Select Case ur.ChangedField

                Case Is = enmFields.EntityName
                    Me.EntityName = ur.OldValue

                Case Is = enmFields.EntityPhone
                    Me.EntityPhone = ur.OldValue

                Case Is = enmFields.EntityURL
                    Me.EntityURL = ur.OldValue


                Case Is = enmFields.RoutingNumber
                    Me.RoutingNumber = ur.OldValue

                Case Is = enmFields.EntityFax
                    Me.EntityFax = ur.OldValue

                Case Is = enmFields.ContactEmail
                    Me.ContactEmail = ur.OldValue

                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If






    End Sub
#End Region
End Class
