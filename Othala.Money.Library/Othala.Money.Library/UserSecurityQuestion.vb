

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class UserSecurityQuestion
    Inherits OthalaBusinessBase
    Implements IUserSecurityQuestion


    Public Enum enmFields
        UserAccountID = 0
        SecurityQuestionID = 1
        Answer = 2
        IsDeleted = 3

    End Enum
#Region "Private Members"
    Private _UserAccountID As Integer
    Private _SecurityQuestionID As Integer
    Private _Answer As String

#End Region

#Region "Constructors"
    Public Sub New()
        MyBase.New()
        Initialize()
    End Sub

    Public Sub New(ByVal ds As DataSet)
        MyBase.New()
        Initialize()
        Me.LoadData(ds)
    End Sub

    Public Sub New(ByVal dr As DataRow)
        MyBase.New()
        Initialize()
        Me.LoadData(dr)
    End Sub
#End Region

#Region "Initialization"
    Private Sub Initialize()
        _UserAccountID = 0
        _SecurityQuestionID = 0
        _Answer = ""


        Me._brokenRules.ClearRules()
        Me._createSpName = "UserSecurityQuestion_Create"
        Me._deleteSpName = "UserSecurityQuestion_Delete"
        Me._loadSpName = "UserSecurityQuestion_Get"
        Me._updateSpName = "UserSecurityQuestion_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("UserAccountID", "User ID", Validation.ValidationRuleType.IsRequired)


        Me._brokenRules.AddRule("SecurityQuestionID", "Security Question ID", Validation.ValidationRuleType.IsRequired)


        Me._brokenRules.AddRule("Answer", "Answer", Validation.ValidationRuleType.IsRequired)

        Me._brokenRules.AddRule("Answer", "Answer", Validation.ValidationRuleType.StringMustBeShorterThanX, 101)





        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()
        _brokenRules.CheckRules("UserAccountID", _UserAccountID)

        _brokenRules.CheckRules("SecurityQuestionID", _SecurityQuestionID)

        _brokenRules.CheckRules("Answer", _Answer)



    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property UserSecurityQuestionID() As Integer Implements Interfaces.IUserSecurityQuestion.UserSecurityQuestionID
        Get
            Return _id
        End Get
    End Property

    Public Property UserAccountID() As Integer Implements Interfaces.IUserSecurityQuestion.UserAccountID
        Get
            Return _UserAccountID
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _UserAccountID <> value Then
                    Dim oldValue As String = _UserAccountID
                    If Not Me.BeforeEdit("UserAccountID", _UserAccountID, value) Then
                        _UserAccountID = value
                        Me._undoMgr.SetLastEdited(Me, UserSecurityQuestion.enmFields.UserAccountID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("UserAccountID", oldValue, _UserAccountID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property SecurityQuestionID() As Integer Implements Interfaces.IUserSecurityQuestion.SecurityQuestionID
        Get
            Return _SecurityQuestionID
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _SecurityQuestionID <> value Then
                    Dim oldValue As String = _SecurityQuestionID
                    If Not Me.BeforeEdit("SecurityQuestionID", _SecurityQuestionID, value) Then
                        _SecurityQuestionID = value
                        Me._undoMgr.SetLastEdited(Me, UserSecurityQuestion.enmFields.SecurityQuestionID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("SecurityQuestionID", oldValue, _SecurityQuestionID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property Answer() As String Implements Interfaces.IUserSecurityQuestion.Answer
        Get
            Return _Answer
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _Answer <> value Then
                    Dim oldValue As String = _Answer
                    If Not Me.BeforeEdit("Answer", _Answer, value) Then
                        _Answer = value
                        Me._undoMgr.SetLastEdited(Me, UserSecurityQuestion.enmFields.Answer, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("Answer", oldValue, _Answer)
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
            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserAccountID", _UserAccountID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@SecurityQuestionID", _SecurityQuestionID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@Answer", _Answer))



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
            _id = CType(dr.Item("UserSecurityQuestionId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("UserSecurityQuestionID")) Then _id = CType(dr.Item("UserSecurityQuestionID"), Integer)
        If Not IsDBNull(dr.Item("UserAccountID")) Then _UserAccountID = CType(dr.Item("UserAccountID"), Integer)

        If Not IsDBNull(dr.Item("SecurityQuestionID")) Then _SecurityQuestionID = CType(dr.Item("SecurityQuestionID"), Integer)

        If Not IsDBNull(dr.Item("Answer")) Then _Answer = dr.Item("Answer").ToString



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
                Case Is = enmFields.UserAccountID
                    Me.UserAccountID = ur.OldValue

                Case Is = enmFields.SecurityQuestionID
                    Me.SecurityQuestionID = ur.OldValue

                Case Is = enmFields.Answer
                    Me.Answer = ur.OldValue



                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If

    End Sub
#End Region
End Class
