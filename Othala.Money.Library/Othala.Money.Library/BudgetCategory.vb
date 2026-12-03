

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class BudgetCategory
    Inherits OthalaBusinessBase
    Implements IBudgetCategory


    Public Enum enmFields
        BudgetCategory = 0
        SubscriberID = 1
        IsDeleted = 2

    End Enum
#Region "Private Members"
    Private _BudgetCategory As String
    Private _UserID As Integer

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
        _BudgetCategory = ""
        _UserID = 0


        Me._brokenRules.ClearRules()
        Me._createSpName = "BudgetCategory_Create"
        Me._deleteSpName = "BudgetCategory_Delete"
        Me._loadSpName = "BudgetCategory_Get"
        Me._updateSpName = "BudgetCategory_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("BudgetCategory", "Category", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("BudgetCategory", "Category", Validation.ValidationRuleType.StringMustBeShorterThanX, 51)

        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()
        _brokenRules.CheckRules("BudgetCategory", _BudgetCategory)

    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property BudgetCategoryID() As Integer Implements Interfaces.IBudgetCategory.BudgetCategoryID
        Get
            Return _id
        End Get
    End Property

    Public Property BudgetCategoryDesc() As String Implements Interfaces.IBudgetCategory.BudgetCategoryDesc
        Get
            Return _BudgetCategory
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _BudgetCategory <> value Then
                    Dim oldValue As String = _BudgetCategory
                    If Not Me.BeforeEdit("BudgetCategory", _BudgetCategory, value) Then
                        _BudgetCategory = value
                        Me._undoMgr.SetLastEdited(Me, BudgetCategory.enmFields.BudgetCategory, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("BudgetCategory", oldValue, _BudgetCategory)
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
            lstParams.Add(New Othala.Common.OthalaDataParameter("@BudgetCategory", _BudgetCategory))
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
            _id = CType(dr.Item("BudgetCategoryId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("BudgetCategoryID")) Then _id = CType(dr.Item("BudgetCategoryID"), Integer)
        If Not IsDBNull(dr.Item("BudgetCategory")) Then _BudgetCategory = dr.Item("BudgetCategory").ToString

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
                Case Is = enmFields.BudgetCategory
                    Me.BudgetCategoryDesc = ur.OldValue

                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If

    End Sub
#End Region
End Class
