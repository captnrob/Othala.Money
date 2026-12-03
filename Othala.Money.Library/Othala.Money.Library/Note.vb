

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class Note
    Inherits OthalaBusinessBase
    Implements INote


    Public Enum enmFields

        NoteText = 1
        IsDeleted = 2

    End Enum
#Region "Private Members"

    Private _UserID As Integer
    Private _NoteText As String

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


        _NoteText = ""


        Me._brokenRules.ClearRules()
        Me._createSpName = "Note_Create"
        Me._deleteSpName = "Note_Delete"
        Me._loadSpName = "Note_Get"
        Me._updateSpName = "Note_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("NoteText", "Note", Validation.ValidationRuleType.StringMustBeShorterThanX, 256)


        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()


        _brokenRules.CheckRules("NoteText", _NoteText)



    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property NoteID() As Integer Implements Interfaces.INote.NoteID
        Get
            Return _id
        End Get
    End Property



    Public Property NoteText() As String Implements Interfaces.INote.NoteText
        Get
            Return _NoteText
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _NoteText <> value Then
                    Dim oldValue As String = _NoteText
                    If Not Me.BeforeEdit("NoteText", _NoteText, value) Then
                        _NoteText = value
                        Me._undoMgr.SetLastEdited(Me, Note.enmFields.NoteText, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("NoteText", oldValue, _NoteText)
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

            lstParams.Add(New Othala.Common.OthalaDataParameter("@NoteText", _NoteText))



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
            _id = CType(dr.Item("NoteId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("NoteID")) Then _id = CType(dr.Item("NoteID"), Integer)
        If Not IsDBNull(dr.Item("NoteText")) Then _NoteText = dr.Item("NoteText").ToString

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

                    Case Is = enmFields.NoteText
                        Me.NoteText = ur.OldValue

                    Case Is = Note.enmFields.IsDeleted
                        Me._isDeleted = ur.OldValue
                End Select
                ValidateMe()
                Me._undoMgr.FinishUndo()
            End If
        End If
    End Sub
#End Region
End Class
