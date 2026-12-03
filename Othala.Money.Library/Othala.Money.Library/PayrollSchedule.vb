

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class PayrollSchedule
    Inherits OthalaBusinessBase
    Implements IPayrollSchedule


    Public Enum enmFields

        EmployerID = 1
        PayrollScheduleDesc = 2
        ScheduleTypeID = 3
        PayrollBaseDate = 4
        IsDeleted = 5

    End Enum
#Region "Private Members"
    Private _UserID As Integer
    Private _EmployerID As Integer
    Private _PayrollScheduleDesc As String
    Private _ScheduleTypeID As ScheduleType
    Private _PayrollBaseDate As Date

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

        _EmployerID = 0
        _PayrollScheduleDesc = ""
        _ScheduleTypeID = 0
        _PayrollBaseDate = Date.MinValue


        Me._brokenRules.ClearRules()
        Me._createSpName = "PayrollSchedule_Create"
        Me._deleteSpName = "PayrollSchedule_Delete"
        Me._loadSpName = "PayrollSchedule_Get"
        Me._updateSpName = "PayrollSchedule_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("EmployerID", "Employer ID", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("PayrollScheduleDesc", "Description", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("PayrollScheduleDesc", "Description", Validation.ValidationRuleType.StringMustBeShorterThanX, 51)
        Me._brokenRules.AddRule("ScheduleTypeID", "Schedule Type", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("PayrollBaseDate", "Payroll Base Date", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("PayrollBaseDate", "Payroll Base Date", Validation.ValidationRuleType.DateMustBeValid)
        Me._brokenRules.AddRule("PayrollBaseDate", "Payroll Base Date", Validation.ValidationRuleType.DateMustBeInPast)

        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()

        _brokenRules.CheckRules("EmployerID", _EmployerID)

        _brokenRules.CheckRules("PayrollScheduleDesc", _PayrollScheduleDesc)

        _brokenRules.CheckRules("ScheduleTypeID", _ScheduleTypeID)

        _brokenRules.CheckRules("PayrollBaseDate", _PayrollBaseDate)



    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property PayrollScheduleID() As Integer Implements Interfaces.IPayrollSchedule.PayrollScheduleID
        Get
            Return _id
        End Get
    End Property

    Public Property EmployerID() As Integer Implements Interfaces.IPayrollSchedule.EmployerID
        Get
            Return _EmployerID
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _EmployerID <> value Then
                    Dim oldValue As String = _EmployerID
                    If Not Me.BeforeEdit("EmployerID", _EmployerID, value) Then
                        _EmployerID = value
                        Me._undoMgr.SetLastEdited(Me, PayrollSchedule.enmFields.EmployerID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("EmployerID", oldValue, _EmployerID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property PayrollScheduleDesc() As String Implements Interfaces.IPayrollSchedule.PayrollScheduleDesc
        Get
            Return _PayrollScheduleDesc
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _PayrollScheduleDesc <> value Then
                    Dim oldValue As String = _PayrollScheduleDesc
                    If Not Me.BeforeEdit("PayrollScheduleDesc", _PayrollScheduleDesc, value) Then
                        _PayrollScheduleDesc = value
                        Me._undoMgr.SetLastEdited(Me, PayrollSchedule.enmFields.PayrollScheduleDesc, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("PayrollScheduleDesc", oldValue, _PayrollScheduleDesc)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property ScheduleTypeID() As ScheduleType Implements Interfaces.IPayrollSchedule.ScheduleTypeID
        Get
            Return _ScheduleTypeID
        End Get
        Set(ByVal value As ScheduleType)
            If Not Me._isDeleted Then
                If _ScheduleTypeID <> value Then
                    Dim oldValue As String = _ScheduleTypeID
                    If Not Me.BeforeEdit("ScheduleTypeID", _ScheduleTypeID, value) Then
                        _ScheduleTypeID = value
                        Me._undoMgr.SetLastEdited(Me, PayrollSchedule.enmFields.ScheduleTypeID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("ScheduleTypeID", oldValue, _ScheduleTypeID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property PayrollBaseDate() As Date Implements Interfaces.IPayrollSchedule.PayrollBaseDate
        Get
            Return _PayrollBaseDate
        End Get
        Set(ByVal value As Date)
            If Not Me._isDeleted Then
                If _PayrollBaseDate <> value Then
                    Dim oldValue As String = _PayrollBaseDate
                    If Not Me.BeforeEdit("PayrollBaseDate", _PayrollBaseDate, value) Then
                        _PayrollBaseDate = value
                        Me._undoMgr.SetLastEdited(Me, PayrollSchedule.enmFields.PayrollBaseDate, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("PayrollBaseDate", oldValue, _PayrollBaseDate)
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

            lstParams.Add(New Othala.Common.OthalaDataParameter("@EmployerID", _EmployerID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollScheduleDesc", _PayrollScheduleDesc))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@ScheduleTypeID", _ScheduleTypeID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollBaseDate", _PayrollBaseDate))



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
            _id = CType(dr.Item("PayrollScheduleId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("PayrollScheduleID")) Then _id = CType(dr.Item("PayrollScheduleID"), Integer)

        If Not IsDBNull(dr.Item("EmployerID")) Then _EmployerID = CType(dr.Item("EmployerID"), Integer)

        If Not IsDBNull(dr.Item("PayrollScheduleDesc")) Then _PayrollScheduleDesc = dr.Item("PayrollScheduleDesc").ToString

        If Not IsDBNull(dr.Item("ScheduleTypeID")) Then _ScheduleTypeID = CType(dr.Item("ScheduleTypeID"), ScheduleType)

        If Not IsDBNull(dr.Item("PayrollBaseDate")) Then _PayrollBaseDate = CType(dr.Item("PayrollBaseDate"), Date)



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

                Case Is = enmFields.EmployerID
                    Me.EmployerID = ur.OldValue

                Case Is = enmFields.PayrollScheduleDesc
                    Me.PayrollScheduleDesc = ur.OldValue


                Case Is = enmFields.PayrollBaseDate
                    Me.PayrollBaseDate = ur.OldValue



                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If

    End Sub
#End Region
End Class
