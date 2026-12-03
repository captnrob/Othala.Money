

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class PayrollAccount
    Inherits OthalaBusinessBase
    Implements IPayrollAccount


    Public Enum enmFields
        EmployeeID = 0
        BaseWage = 1
        BaseWageType = 2
        Exemptions = 3
        IsDeleted = 4

    End Enum
#Region "Private Members"
    Private WithEvents _PayrollSchedule As IPayrollSchedule
    Private _EmployeeID As Integer
    Private _BaseWage As Double
    Private _BaseWageType As BaseWageTypes
    Private _Exemptions As Integer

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
        _PayrollSchedule = New PayrollSchedule(_UserID)
        _EmployeeID = 0
        _BaseWage = 0
        _BaseWageType = BaseWageTypes.Salary
        _Exemptions = 0


        Me._brokenRules.ClearRules()
        Me._createSpName = "PayrollAccount_Create"
        Me._deleteSpName = "PayrollAccount_Delete"
        Me._loadSpName = "PayrollAccount_Get"
        Me._updateSpName = "PayrollAccount_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("EmployeeID", "Employee ID", Validation.ValidationRuleType.IsRequired)


        Me._brokenRules.AddRule("BaseWage", "Base Wage", Validation.ValidationRuleType.IsRequired)


        Me._brokenRules.AddRule("BaseWageType", "Base Wage Type", Validation.ValidationRuleType.IsRequired)





        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()
        _brokenRules.CheckRules("EmployeeID", _EmployeeID)

        _brokenRules.CheckRules("BaseWage", _BaseWage)

        _brokenRules.CheckRules("BaseWageType", _BaseWageType)




    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property PayrollAccountID() As Integer Implements Interfaces.IPayrollAccount.PayrollAccountID
        Get
            Return _id
        End Get
    End Property

    Public Property PayrollSchedule() As IPayrollSchedule Implements Interfaces.IPayrollAccount.PayrollSchedule
        Get
            Return _PayrollSchedule
        End Get
        Set(ByVal value As IPayrollSchedule)
            If Not Me._isDeleted Then
                If _PayrollSchedule.PayrollScheduleID <> value.PayrollScheduleID Then
                    _PayrollSchedule = value
					_isDirty = True
				End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set
    End Property

    Public Property EmployeeID() As Integer Implements Interfaces.IPayrollAccount.EmployeeID
        Get
            Return _EmployeeID
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _EmployeeID <> value Then
                    Dim oldValue As String = _EmployeeID
                    If Not Me.BeforeEdit("EmployeeID", _EmployeeID, value) Then
                        _EmployeeID = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccount.enmFields.EmployeeID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("EmployeeID", oldValue, _EmployeeID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property BaseWage() As Double Implements Interfaces.IPayrollAccount.BaseWage
        Get
            Return _BaseWage
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _BaseWage <> value Then
                    Dim oldValue As String = _BaseWage
                    If Not Me.BeforeEdit("BaseWage", _BaseWage, value) Then
                        _BaseWage = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccount.enmFields.BaseWage, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("BaseWage", oldValue, _BaseWage)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property BaseWageType() As BaseWageTypes Implements Interfaces.IPayrollAccount.BaseWageType
        Get
            Return _BaseWageType
        End Get
        Set(ByVal value As BaseWageTypes)
            If Not Me._isDeleted Then
                If _BaseWageType <> value Then
                    Dim oldValue As String = _BaseWageType
                    If Not Me.BeforeEdit("BaseWageType", _BaseWageType, value) Then
                        _BaseWageType = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccount.enmFields.BaseWageType, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("BaseWageType", oldValue, _BaseWageType)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property Exemptions() As Integer Implements Interfaces.IPayrollAccount.Exemptions
        Get
            Return _Exemptions
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _Exemptions <> value Then
                    Dim oldValue As String = _Exemptions
                    If Not Me.BeforeEdit("Exemptions", _Exemptions, value) Then
                        _Exemptions = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccount.enmFields.Exemptions, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("Exemptions", oldValue, _Exemptions)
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
            lstParams.Add(New Othala.Common.OthalaDataParameter("@EmployeeID", _EmployeeID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@BaseWage", _BaseWage))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@BaseWageTypeID", _BaseWageType))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@Exemptions", _Exemptions))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollScheduleID", _PayrollSchedule.PayrollScheduleID))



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
            _id = CType(dr.Item("ID"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("ID")) Then _id = CType(dr.Item("ID"), Integer)
        Me._PayrollSchedule.LoadData(dr)

        If Not IsDBNull(dr.Item("EmployeeID")) Then _EmployeeID = CType(dr.Item("EmployeeID"), Integer)

        If Not IsDBNull(dr.Item("BaseWage")) Then _BaseWage = CType(dr.Item("BaseWage"), Double)

        If Not IsDBNull(dr.Item("BaseWageTypeID")) Then _BaseWageType = CType(dr.Item("BaseWageTypeID"), BaseWageTypes)

        If Not IsDBNull(dr.Item("Exemptions")) Then _Exemptions = CType(dr.Item("Exemptions"), Integer)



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
                Case Is = enmFields.EmployeeID
                    Me.EmployeeID = ur.OldValue

                Case Is = enmFields.BaseWage
                    Me.BaseWage = ur.OldValue


                Case Is = enmFields.Exemptions
                    Me.Exemptions = ur.OldValue



                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If

    End Sub
#End Region
End Class
