

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class Budget
    Inherits OthalaBusinessBase
    Implements IBudget


    Public Enum enmFields
        SubscriberID = 0
        BudgetName = 1
        IsDefault = 2
        IsDeleted = 3

    End Enum
#Region "Private Members"
    Private _UserID As Integer
    Private _BudgetName As String
    Private _IsDefault As Boolean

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
        _UserID = 0
        _BudgetName = ""
        _IsDefault = False


        Me._brokenRules.ClearRules()
        Me._createSpName = "Budget_Create"
        Me._deleteSpName = "Budget_Delete"
        Me._loadSpName = "Budget_Get"
        Me._updateSpName = "Budget_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("BudgetName", "Budget Name", Validation.ValidationRuleType.IsRequired)

        Me._brokenRules.AddRule("BudgetName", "Budget Name", Validation.ValidationRuleType.StringMustBeShorterThanX, 26)

        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()
        _brokenRules.CheckRules("BudgetName", _BudgetName)

    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property BudgetID() As Integer Implements Interfaces.IBudget.BudgetID
        Get
            Return _id
        End Get
    End Property



    Public Property BudgetName() As String Implements Interfaces.IBudget.BudgetName
        Get
            Return _BudgetName
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _BudgetName <> value Then
                    Dim oldValue As String = _BudgetName
                    If Not Me.BeforeEdit("BudgetName", _BudgetName, value) Then
                        _BudgetName = value
                        Me._undoMgr.SetLastEdited(Me, Budget.enmFields.BudgetName, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("BudgetName", oldValue, _BudgetName)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property IsDefault() As Boolean Implements Interfaces.IBudget.IsDefault
        Get
            Return _IsDefault
        End Get
        Set(ByVal value As Boolean)
            If Not Me._isDeleted Then
                If _IsDefault <> value Then
                    Dim oldValue As Boolean = _IsDefault
                    If Not Me.BeforeEdit("IsDefault", _IsDefault, value) Then
                        _IsDefault = value
                        Me._undoMgr.SetLastEdited(Me, Budget.enmFields.IsDefault, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("IsDefault", oldValue, _IsDefault)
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

            lstParams.Add(New Othala.Common.OthalaDataParameter("@BudgetName", _BudgetName))

            If _IsDefault Then
                lstParams.Add(New Othala.Common.OthalaDataParameter("@IsDefault", 1))
            Else
                lstParams.Add(New Othala.Common.OthalaDataParameter("@IsDefault", 0))
            End If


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
            _id = CType(dr.Item("BudgetId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("BudgetID")) Then _id = CType(dr.Item("BudgetID"), Integer)

        If Not IsDBNull(dr.Item("BudgetName")) Then _BudgetName = dr.Item("BudgetName").ToString

        If Not IsDBNull(dr.Item("IsDefault")) Then _IsDefault = (CType(dr.Item("IsDefault"), Integer) = 1)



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

                Case Is = enmFields.BudgetName
                    Me.BudgetName = ur.OldValue

                Case Is = enmFields.IsDefault
                    Me.IsDefault = ur.OldValue



                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If

    End Sub
#End Region
End Class
