

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class Employer
    Inherits OthalaBusinessBase
    Implements IEmployer


    Public Enum enmFields
        EmployerName = 0
        PayrollURL = 1
        SubscriberID = 2
        EmployerPhone = 3
        IsDeleted = 4
    End Enum
#Region "Private Members"

    Private _EmployerName As String
    Private _PayrollURL As String
    Private WithEvents _Note As INote
    Private _UserID As Integer
    Private WithEvents _Address As IAddress
    Private _EmployerPhone As String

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

        _EmployerName = ""
        _PayrollURL = ""
        _Note = New Note(_UserID)

        _Address = New Address(_UserID)
        _EmployerPhone = ""
        Me._children.Add(_Note)
        Me._children.Add(_Address)

        Me._brokenRules.ClearRules()
        Me._createSpName = "Employer_Create"
        Me._deleteSpName = "Employer_Delete"
        Me._loadSpName = "Employer_Get"
        Me._updateSpName = "Employer_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("EmployerName", "Employer Name", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("PayrollURL", "Payroll URL", Validation.ValidationRuleType.MustBeValidUrl)
        Me._brokenRules.AddRule("EmployerPhone", "Employer Phone", Validation.ValidationRuleType.MustBeValidPhone)
        Me._brokenRules.AddRule("Address", "Address", Validation.ValidationRuleType.ObjectMustBeValid)

        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()
        _brokenRules.CheckRules("EmployerName", _EmployerName)
        _brokenRules.CheckRules("PayrollURL", _PayrollURL)
        _brokenRules.CheckRules("EmployerPhone", _EmployerPhone)
        _brokenRules.CheckRules("Address", _Address)
    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property EmployerID() As Integer Implements Interfaces.IEmployer.EmployerID
        Get
            Return _id
        End Get
    End Property

    Public Property EmployerName() As String Implements Interfaces.IEmployer.EmployerName
        Get
            Return _EmployerName
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _EmployerName <> value Then
                    Dim oldValue As String = _EmployerName
                    If Not Me.BeforeEdit("EmployerName", _EmployerName, value) Then
                        _EmployerName = value
                        Me._undoMgr.SetLastEdited(Me, Employer.enmFields.EmployerName, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("EmployerName", oldValue, _EmployerName)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property PayrollURL() As String Implements Interfaces.IEmployer.PayrollURL
        Get
            Return _PayrollURL
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _PayrollURL <> value Then
                    Dim oldValue As String = _PayrollURL
                    If Not Me.BeforeEdit("PayrollURL", _PayrollURL, value) Then
                        _PayrollURL = value
                        Me._undoMgr.SetLastEdited(Me, Employer.enmFields.PayrollURL, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("PayrollURL", oldValue, _PayrollURL)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public ReadOnly Property Note() As INote Implements Interfaces.IEmployer.Note
        Get
            Return _Note
        End Get
    End Property


    Public ReadOnly Property Address() As IAddress Implements Interfaces.IEmployer.Address
        Get
            Return _Address
        End Get
    End Property

    Public Property EmployerPhone() As String Implements Interfaces.IEmployer.EmployerPhone
        Get
            Return _EmployerPhone
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _EmployerPhone <> value Then
                    Dim oldValue As String = _EmployerPhone
                    If Not Me.BeforeEdit("EmployerPhone", _EmployerPhone, value) Then
                        _EmployerPhone = value
                        Me._undoMgr.SetLastEdited(Me, Employer.enmFields.EmployerPhone, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("EmployerPhone", oldValue, _EmployerPhone)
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
            lstParams.Add(New Othala.Common.OthalaDataParameter("@EmployerName", _EmployerName))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollURL", _PayrollURL))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@EmployerPhone", _EmployerPhone))
            If Me._Address.Id > 0 Then lstParams.Add(New Othala.Common.OthalaDataParameter("@AddressID", _Address.Id))
            If Me._Note.Id > 0 Then lstParams.Add(New Othala.Common.OthalaDataParameter("@NoteID", _Note.Id))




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
            _id = CType(dr.Item("EmployerId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("EmployerID")) Then _id = CType(dr.Item("EmployerID"), Integer)

        If Not IsDBNull(dr.Item("EmployerName")) Then _EmployerName = dr.Item("EmployerName").ToString

        If Not IsDBNull(dr.Item("PayrollURL")) Then _PayrollURL = dr.Item("PayrollURL").ToString

        Me._Note.LoadData(dr)


        Me._Address.LoadData(dr)

        If Not IsDBNull(dr.Item("EmployerPhone")) Then _EmployerPhone = dr.Item("EmployerPhone").ToString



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

                Case Is = enmFields.EmployerName

                    Me.EmployerName = ur.OldValue

                Case Is = enmFields.PayrollURL
                    Me.PayrollURL = ur.OldValue

                Case Is = enmFields.EmployerPhone
                    Me.EmployerPhone = ur.OldValue



                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If

    End Sub
#End Region
End Class
