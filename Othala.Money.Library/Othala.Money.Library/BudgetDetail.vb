

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class BudgetDetail
    Inherits OthalaBusinessBase
    Implements IBudgetDetail


    Public Enum enmFields
        BudgetID = 0
        SubscriberID = 1
        PayrollCalendarID = 2
        BudgetCategoryID = 3
        BudgetedAmount = 4
        IsDeleted = 5

    End Enum
#Region "Private Members"
    Private _BudgetID As Integer
    Private _UserID As Integer
    Private _PayrollCalendarID As Integer
    Private _BudgetCategoryID As Integer
    Private _BudgetedAmount As Double

#End Region

#Region "Constructors"
    Public Sub New(iUserId As Integer)
        MyBase.New()
        Initialize()
        _UserID = iUserId
    End Sub

    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        Initialize()
        _UserID = iUserId
        Me.LoadData(ds)
    End Sub

    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()
        Initialize()
        _UserID = iUserId
        Me.LoadData(dr)
    End Sub
#End Region

#Region "Initialization"
    Private Sub Initialize()
        _BudgetID = 0
        _UserID = 0
        _PayrollCalendarID = 0
        _BudgetCategoryID = 0
        _BudgetedAmount = 0


        Me._brokenRules.ClearRules()
        Me._createSpName = "BudgetDetail_Create"
        Me._deleteSpName = "BudgetDetail_Delete"
        Me._loadSpName = "BudgetDetail_Get"
        Me._updateSpName = "BudgetDetail_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("BudgetID", "Budget ID", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("PayrollCalendarID", "Payroll Calendar ID", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("BudgetCategoryID", "Budget Category ID", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("BudgetedAmount", "Budgeted Amount", Validation.ValidationRuleType.NumberMustBePositive)

        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()
        _brokenRules.CheckRules("BudgetID", _BudgetID)
        _brokenRules.CheckRules("PayrollCalendarID", _PayrollCalendarID)
        _brokenRules.CheckRules("BudgetCategoryID", _BudgetCategoryID)
        _brokenRules.CheckRules("BudgetedAmount", _BudgetedAmount)
    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property BudgetDetailID() As Integer Implements Interfaces.IBudgetDetail.BudgetDetailID
        Get
            Return _id
        End Get
    End Property

    Public Property BudgetID() As Integer Implements Interfaces.IBudgetDetail.BudgetID
        Get
            Return _BudgetID
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _BudgetID <> value Then
                    Dim oldValue As String = _BudgetID
                    If Not Me.BeforeEdit("BudgetID", _BudgetID, value) Then
                        _BudgetID = value
                        Me._undoMgr.SetLastEdited(Me, BudgetDetail.enmFields.BudgetID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("BudgetID", oldValue, _BudgetID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property


    Public Property PayrollCalendarID() As Integer Implements Interfaces.IBudgetDetail.PayrollCalendarID
        Get
            Return _PayrollCalendarID
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _PayrollCalendarID <> value Then
                    Dim oldValue As String = _PayrollCalendarID
                    If Not Me.BeforeEdit("PayrollCalendarID", _PayrollCalendarID, value) Then
                        _PayrollCalendarID = value
                        Me._undoMgr.SetLastEdited(Me, BudgetDetail.enmFields.PayrollCalendarID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("PayrollCalendarID", oldValue, _PayrollCalendarID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property BudgetCategoryID() As Integer Implements Interfaces.IBudgetDetail.BudgetCategoryID
        Get
            Return _BudgetCategoryID
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _BudgetCategoryID <> value Then
                    Dim oldValue As String = _BudgetCategoryID
                    If Not Me.BeforeEdit("BudgetCategoryID", _BudgetCategoryID, value) Then
                        _BudgetCategoryID = value
                        Me._undoMgr.SetLastEdited(Me, BudgetDetail.enmFields.BudgetCategoryID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("BudgetCategoryID", oldValue, _BudgetCategoryID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property BudgetedAmount() As Double Implements Interfaces.IBudgetDetail.BudgetedAmount
        Get
            Return _BudgetedAmount
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _BudgetedAmount <> value Then
                    Dim oldValue As String = _BudgetedAmount
                    If Not Me.BeforeEdit("BudgetedAmount", _BudgetedAmount, value) Then
                        _BudgetedAmount = value
                        Me._undoMgr.SetLastEdited(Me, BudgetDetail.enmFields.BudgetedAmount, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("BudgetedAmount", oldValue, _BudgetedAmount)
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
            lstParams.Add(New Othala.Common.OthalaDataParameter("@BudgetID", _BudgetID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollCalendarID", _PayrollCalendarID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@BudgetCategoryID", _BudgetCategoryID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@BudgetedAmount", _BudgetedAmount))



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
            _id = CType(dr.Item("BudgetDetailId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("BudgetDetailID")) Then _id = CType(dr.Item("BudgetDetailID"), Integer)
        If Not IsDBNull(dr.Item("BudgetID")) Then _BudgetID = CType(dr.Item("BudgetID"), Integer)

        If Not IsDBNull(dr.Item("PayrollCalendarID")) Then _PayrollCalendarID = CType(dr.Item("PayrollCalendarID"), Integer)

        If Not IsDBNull(dr.Item("BudgetCategoryID")) Then _BudgetCategoryID = CType(dr.Item("BudgetCategoryID"), Integer)

        If Not IsDBNull(dr.Item("BudgetedAmount")) Then _BudgetedAmount = CType(dr.Item("BudgetedAmount"), Double)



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
                Case Is = enmFields.BudgetID
                    Me.BudgetID = ur.OldValue

                Case Is = enmFields.PayrollCalendarID
                    Me.PayrollCalendarID = ur.OldValue

                Case Is = enmFields.BudgetCategoryID
                    Me.BudgetCategoryID = ur.OldValue

                Case Is = enmFields.BudgetedAmount
                    Me.BudgetedAmount = ur.OldValue



                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If

    End Sub
#End Region
End Class
