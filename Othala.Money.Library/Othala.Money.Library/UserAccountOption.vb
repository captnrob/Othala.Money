

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class UserAccountOption
    Inherits OthalaBusinessBase
    Implements IUserAccountOption


    Public Enum enmFields
        UserAccountID = 0
        OptionName = 1
        OptionSetting = 2
        IsDeleted = 3

    End Enum
#Region "Private Members"

    Private _UserAccountID As String
    Private _OptionName As String
    Private _OptionSetting As Integer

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

        _UserAccountID = ""
        _OptionName = ""
        _OptionSetting = 0


        Me._brokenRules.ClearRules()
        Me._createSpName = "UserAccountOption_Create"
        Me._deleteSpName = "UserAccountOption_Delete"
        Me._loadSpName = "UserAccountOption_Get"
        Me._updateSpName = "UserAccountOption_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("UserAccountID", "User Account ID", Validation.ValidationRuleType.IsRequired)


        Me._brokenRules.AddRule("OptionName", "Option", Validation.ValidationRuleType.IsRequired)


        Me._brokenRules.AddRule("OptionSetting", "Setting", Validation.ValidationRuleType.IsRequired)





        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()
        _brokenRules.CheckRules("UserAccountID", _UserAccountID)

        _brokenRules.CheckRules("OptionName", _OptionName)

        _brokenRules.CheckRules("OptionSetting", _OptionSetting)



    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property UserAccountOptionID() As Integer Implements Interfaces.IUserAccountOption.UserAccountOptionID
        Get
            Return _id
        End Get
    End Property

    Public Property UserAccountID() As String Implements Interfaces.IUserAccountOption.UserAccountID
        Get
            Return _UserAccountID
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _UserAccountID <> value Then
                    Dim oldValue As String = _UserAccountID
                    If Not Me.BeforeEdit("UserAccountID", _UserAccountID, value) Then
                        _UserAccountID = value
                        Me._undoMgr.SetLastEdited(Me, UserAccountOption.enmFields.UserAccountID, oldValue)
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

    Public Property OptionName() As String Implements Interfaces.IUserAccountOption.OptionName
        Get
            Return _OptionName
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _OptionName <> value Then
                    Dim oldValue As String = _OptionName
                    If Not Me.BeforeEdit("OptionName", _OptionName, value) Then
                        _OptionName = value
                        Me._undoMgr.SetLastEdited(Me, UserAccountOption.enmFields.OptionName, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("OptionName", oldValue, _OptionName)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property OptionSetting() As Integer Implements Interfaces.IUserAccountOption.OptionSetting
        Get
            Return _OptionSetting
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _OptionSetting <> value Then
                    Dim oldValue As String = _OptionSetting
                    If Not Me.BeforeEdit("OptionSetting", _OptionSetting, value) Then
                        _OptionSetting = value
                        Me._undoMgr.SetLastEdited(Me, UserAccountOption.enmFields.OptionSetting, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("OptionSetting", oldValue, _OptionSetting)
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

            lstParams.Add(New Othala.Common.OthalaDataParameter("@OptionName", _OptionName))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@OptionSetting", _OptionSetting))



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
            _id = CType(dr.Item("UserAccountOptionId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("UserAccountOptionID")) Then _id = CType(dr.Item("UserAccountOptionID"), Integer)

        If Not IsDBNull(dr.Item("UserAccountID")) Then _UserAccountID = dr.Item("UserAccountID").ToString

        If Not IsDBNull(dr.Item("OptionName")) Then _OptionName = dr.Item("OptionName").ToString

        If Not IsDBNull(dr.Item("OptionSetting")) Then _OptionSetting = CType(dr.Item("OptionSetting"), Integer)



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
                _undoMgr.StartUndo()
                Select Case ur.ChangedField

                    Case Is = enmFields.UserAccountID
                        Me.UserAccountID = ur.OldValue

                    Case Is = enmFields.OptionName
                        Me.OptionName = ur.OldValue

                    Case Is = enmFields.OptionSetting
                        Me.OptionSetting = ur.OldValue



                    Case Is = UserAccountOption.enmFields.IsDeleted
                        Me._isDeleted = ur.OldValue
                End Select
                ValidateMe()
                Me._undoMgr.FinishUndo()
            End If
        End If
    End Sub
#End Region
End Class
