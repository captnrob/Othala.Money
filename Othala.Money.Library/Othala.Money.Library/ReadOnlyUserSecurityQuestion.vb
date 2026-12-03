

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyUserSecurityQuestion
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyUserSecurityQuestion



    Private _UserAccountID As Integer
    Private _SecurityQuestionID As Integer
    Private _Answer As String


    Public Sub New()
        MyBase.New()

        Me._loadSpName = "UserSecurityQuestion_Get"

        _UserAccountID = 0
        _SecurityQuestionID = 0
        _Answer = ""

    End Sub
    Public Sub New(ByVal dr As DataRow)
        MyBase.New()

        _UserAccountID = 0
        _SecurityQuestionID = 0
        _Answer = ""


        Me._loadSpName = "UserSecurityQuestion_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet)
        MyBase.New()
        _UserAccountID = 0
        _SecurityQuestionID = 0
        _Answer = ""

        Me._loadSpName = "UserSecurityQuestion_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property UserSecurityQuestionID() As Integer Implements Interfaces.IReadOnlyUserSecurityQuestion.UserSecurityQuestionID
        Get
            Return _id
        End Get
    End Property

    Public ReadOnly Property UserAccountID() As Integer Implements Interfaces.IReadOnlyUserSecurityQuestion.UserAccountID
        Get
            Return _UserAccountID
        End Get
    End Property

    Public ReadOnly Property SecurityQuestionID() As Integer Implements Interfaces.IReadOnlyUserSecurityQuestion.SecurityQuestionID
        Get
            Return _SecurityQuestionID
        End Get
    End Property

    Public ReadOnly Property Answer() As String Implements Interfaces.IReadOnlyUserSecurityQuestion.Answer
        Get
            Return _Answer
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("UserSecurityQuestionId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("UserSecurityQuestionID")) Then _id = CType(dr.Item("UserSecurityQuestionID"), Integer)

        If Not IsDBNull(dr.Item("UserAccountID")) Then _UserAccountID = CType(dr.Item("UserAccountID"), Integer)

        If Not IsDBNull(dr.Item("SecurityQuestionID")) Then _SecurityQuestionID = CType(dr.Item("SecurityQuestionID"), Integer)

        If Not IsDBNull(dr.Item("Answer")) Then _Answer = dr.Item("Answer").ToString



    End Sub


End Class
