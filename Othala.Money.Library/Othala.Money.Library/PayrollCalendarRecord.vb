

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class PayrollCalendarRecord
    Inherits OthalaBusinessBase
    Implements IPayrollCalendarRecord


    Public Enum enmFields
        PayrollScheduleID = 1
        PayrollPeriodStart = 2
        PayrollPeriodEnd = 3
        PayrollDate = 4
        IsDeleted = 5

    End Enum
#Region "Private Members"
    Private _UserID As String
    Private _PayrollScheduleID As Integer
    Private _PayrollPeriodStart As Date
    Private _PayrollPeriodEnd As Date
    Private _PayrollDate As Date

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

        _PayrollScheduleID = 0
        _PayrollPeriodStart = Date.MinValue
        _PayrollPeriodEnd = Date.MinValue
        _PayrollDate = Date.MinValue


        Me._brokenRules.ClearRules()
        Me._createSpName = "PayrollCalendarRecord_Create"
        Me._deleteSpName = "PayrollCalendarRecord_Delete"
        Me._loadSpName = "PayrollCalendarRecord_Get"
        Me._updateSpName = "PayrollCalendarRecord_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("PayrollScheduleID", "Payroll Schedule ID", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("PayrollPeriodStart", "Period Start Date", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("PayrollPeriodStart", "Period Start Date", Validation.ValidationRuleType.DateMustBeValid)
        Me._brokenRules.AddRule("PayrollPeriodEnd", "Peroid End Date", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("PayrollPeriodEnd", "Peroid End Date", Validation.ValidationRuleType.DateMustBeValid)
        Me._brokenRules.AddRule("PayrollDate", "Payroll Date", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("PayrollDate", "Payroll Date", Validation.ValidationRuleType.DateMustBeValid)


        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()
        _brokenRules.CheckRules("PayrollScheduleID", _PayrollScheduleID)
        _brokenRules.CheckRules("PayrollPeriodStart", _PayrollPeriodStart)
        _brokenRules.CheckRules("PayrollPeriodEnd", _PayrollPeriodEnd)
        _brokenRules.CheckRules("PayrollDate", _PayrollDate)
    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property PayrollCalendarID() As Integer Implements Interfaces.IPayrollCalendarRecord.PayrollCalendarID
        Get
            Return _id
        End Get
    End Property

    Public Property PayrollScheduleID() As Integer Implements Interfaces.IPayrollCalendarRecord.PayrollScheduleID
        Get
            Return _PayrollScheduleID
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _PayrollScheduleID <> value Then
                    Dim oldValue As String = _PayrollScheduleID
                    If Not Me.BeforeEdit("PayrollScheduleID", _PayrollScheduleID, value) Then
                        _PayrollScheduleID = value
                        Me._undoMgr.SetLastEdited(Me, PayrollCalendarRecord.enmFields.PayrollScheduleID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("PayrollScheduleID", oldValue, _PayrollScheduleID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property PayrollPeriodStart() As Date Implements Interfaces.IPayrollCalendarRecord.PayrollPeriodStart
        Get
            Return _PayrollPeriodStart
        End Get
        Set(ByVal value As Date)
            If Not Me._isDeleted Then
                If _PayrollPeriodStart <> value Then
                    Dim oldValue As String = _PayrollPeriodStart
                    If Not Me.BeforeEdit("PayrollPeriodStart", _PayrollPeriodStart, value) Then
                        _PayrollPeriodStart = value
                        Me._undoMgr.SetLastEdited(Me, PayrollCalendarRecord.enmFields.PayrollPeriodStart, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("PayrollPeriodStart", oldValue, _PayrollPeriodStart)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property PayrollPeriodEnd() As Date Implements Interfaces.IPayrollCalendarRecord.PayrollPeriodEnd
        Get
            Return _PayrollPeriodEnd
        End Get
        Set(ByVal value As Date)
            If Not Me._isDeleted Then
                If _PayrollPeriodEnd <> value Then
                    Dim oldValue As String = _PayrollPeriodEnd
                    If Not Me.BeforeEdit("PayrollPeriodEnd", _PayrollPeriodEnd, value) Then
                        _PayrollPeriodEnd = value
                        Me._undoMgr.SetLastEdited(Me, PayrollCalendarRecord.enmFields.PayrollPeriodEnd, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("PayrollPeriodEnd", oldValue, _PayrollPeriodEnd)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property PayrollDate() As Date Implements Interfaces.IPayrollCalendarRecord.PayrollDate
        Get
            Return _PayrollDate
        End Get
        Set(ByVal value As Date)
            If Not Me._isDeleted Then
                If _PayrollDate <> value Then
                    Dim oldValue As String = _PayrollDate
                    If Not Me.BeforeEdit("PayrollDate", _PayrollDate, value) Then
                        _PayrollDate = value
                        Me._undoMgr.SetLastEdited(Me, PayrollCalendarRecord.enmFields.PayrollDate, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("PayrollDate", oldValue, _PayrollDate)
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

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollScheduleID", _PayrollScheduleID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollPeriodStart", _PayrollPeriodStart))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollPeriodEnd", _PayrollPeriodEnd))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollDate", _PayrollDate))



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
            _id = CType(dr.Item("PayrollCalendarID"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("PayrollCalendarID")) Then _id = CType(dr.Item("PayrollCalendarID"), Integer)

        If Not IsDBNull(dr.Item("PayrollScheduleID")) Then _PayrollScheduleID = CType(dr.Item("PayrollScheduleID"), Integer)

        If Not IsDBNull(dr.Item("PayrollPeriodStart")) Then _PayrollPeriodStart = CType(dr.Item("PayrollPeriodStart"), Date)

        If Not IsDBNull(dr.Item("PayrollPeriodEnd")) Then _PayrollPeriodEnd = CType(dr.Item("PayrollPeriodEnd"), Date)

        If Not IsDBNull(dr.Item("PayrollDate")) Then _PayrollDate = CType(dr.Item("PayrollDate"), Date)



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
                Case Is = enmFields.PayrollScheduleID
                    Me.PayrollScheduleID = ur.OldValue

                Case Is = enmFields.PayrollPeriodStart
                    Me.PayrollPeriodStart = ur.OldValue

                Case Is = enmFields.PayrollPeriodEnd
                    Me.PayrollPeriodEnd = ur.OldValue

                Case Is = enmFields.PayrollDate
                    Me.PayrollDate = ur.OldValue



                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If

    End Sub
#End Region
End Class
