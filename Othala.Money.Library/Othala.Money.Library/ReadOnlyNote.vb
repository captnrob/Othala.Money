

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyNote
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyNote



    Private _NoteID As Integer
    Private _UserID As Integer
    Private _NoteText As String


    Public Sub New(iUserId As Integer)
        MyBase.New()

        Me._loadSpName = "Note_Get"

        _NoteID = 0
        _UserID = iUserId
        _NoteText = ""

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()

        _NoteID = 0
        _UserID = iUserId
        _NoteText = ""


        Me._loadSpName = "Note_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _NoteID = 0
        _UserID = iUserId
        _NoteText = ""

        Me._loadSpName = "Note_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property NoteID() As Integer Implements Interfaces.IReadOnlyNote.NoteID
        Get
            Return _NoteID
        End Get
    End Property



    Public ReadOnly Property NoteText() As String Implements Interfaces.IReadOnlyNote.NoteText
        Get
            Return _NoteText
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("NoteId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("NoteID")) Then _NoteID = CType(dr.Item("NoteID"), Integer)

        If Not IsDBNull(dr.Item("NoteText")) Then _NoteText = dr.Item("NoteText").ToString



    End Sub


End Class
