

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class Employee
    Inherits OthalaBusinessBase
    Implements IEmployee


    Public Enum enmFields

        EmployeeFirstName = 1
        EmployeeLastName = 2
        DateOfHire = 3
        DateTerminated = 4
        EmployerID = 5
        IsDeleted = 6

    End Enum
#Region "Private Members"
    Private _UserID As Integer
    Private _EmployeeFirstName As String
    Private _EmployeeLastName As String
    Private _DateOfHire As Date
    Private _DateTerminated As Date
    Private _EmployerID As Integer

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
        _EmployeeFirstName = ""
        _EmployeeLastName = ""
        _DateOfHire = Date.MinValue
        _DateTerminated = Date.MinValue
        _EmployerID = 0


        Me._brokenRules.ClearRules()
        Me._createSpName = "Employee_Create"
        Me._deleteSpName = "Employee_Delete"
        Me._loadSpName = "Employee_Get"
        Me._updateSpName = "Employee_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("EmployeeFirstName", "First Name", Validation.ValidationRuleType.StringMustBeShorterThanX, 51)
        Me._brokenRules.AddRule("EmployeeLastName", "Last Name", Validation.ValidationRuleType.StringMustBeShorterThanX, 51)
        Me._brokenRules.AddRule("DateOfHire", "Date Of Hire", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("DateOfHire", "Date Of Hire", Validation.ValidationRuleType.DateMustBeValid)
        Me._brokenRules.AddRule("DateTerminated", "Date Terminated", Validation.ValidationRuleType.DateMustBeValid)
        Me._brokenRules.AddRule("EmployerID", "Employer ID", Validation.ValidationRuleType.IsRequired)

        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()

        _brokenRules.CheckRules("EmployeeFirstName", _EmployeeFirstName)

        _brokenRules.CheckRules("EmployeeLastName", _EmployeeLastName)

        _brokenRules.CheckRules("DateOfHire", _DateOfHire)

        _brokenRules.CheckRules("DateTerminated", _DateTerminated)

        _brokenRules.CheckRules("EmployerID", _EmployerID)

    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property EmployeeID() As Integer Implements Interfaces.IEmployee.EmployeeID
        Get
            Return _id
        End Get
    End Property



    Public Property EmployeeFirstName() As String Implements Interfaces.IEmployee.EmployeeFirstName
        Get
            Return _EmployeeFirstName
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _EmployeeFirstName <> value Then
                    Dim oldValue As String = _EmployeeFirstName
                    If Not Me.BeforeEdit("EmployeeFirstName", _EmployeeFirstName, value) Then
                        _EmployeeFirstName = value
                        Me._undoMgr.SetLastEdited(Me, Employee.enmFields.EmployeeFirstName, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("EmployeeFirstName", oldValue, _EmployeeFirstName)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property EmployeeLastName() As String Implements Interfaces.IEmployee.EmployeeLastName
        Get
            Return _EmployeeLastName
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _EmployeeLastName <> value Then
                    Dim oldValue As String = _EmployeeLastName
                    If Not Me.BeforeEdit("EmployeeLastName", _EmployeeLastName, value) Then
                        _EmployeeLastName = value
                        Me._undoMgr.SetLastEdited(Me, Employee.enmFields.EmployeeLastName, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("EmployeeLastName", oldValue, _EmployeeLastName)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property DateOfHire() As Date Implements Interfaces.IEmployee.DateOfHire
        Get
            Return _DateOfHire
        End Get
        Set(ByVal value As Date)
            If Not Me._isDeleted Then
                If _DateOfHire <> value Then
                    Dim oldValue As String = _DateOfHire
                    If Not Me.BeforeEdit("DateOfHire", _DateOfHire, value) Then
                        _DateOfHire = value
                        Me._undoMgr.SetLastEdited(Me, Employee.enmFields.DateOfHire, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("DateOfHire", oldValue, _DateOfHire)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property DateTerminated() As Date Implements Interfaces.IEmployee.DateTerminated
        Get
            Return _DateTerminated
        End Get
        Set(ByVal value As Date)
            If Not Me._isDeleted Then
                If _DateTerminated <> value Then
                    Dim oldValue As String = _DateTerminated
                    If Not Me.BeforeEdit("DateTerminated", _DateTerminated, value) Then
                        _DateTerminated = value
                        Me._undoMgr.SetLastEdited(Me, Employee.enmFields.DateTerminated, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("DateTerminated", oldValue, _DateTerminated)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property EmployerID() As Integer Implements Interfaces.IEmployee.EmployerID
        Get
            Return _EmployerID
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _EmployerID <> value Then
                    Dim oldValue As String = _EmployerID
                    If Not Me.BeforeEdit("EmployerID", _EmployerID, value) Then
                        _EmployerID = value
                        Me._undoMgr.SetLastEdited(Me, Employee.enmFields.EmployerID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("EmployerID", oldValue, _EmployerID)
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

            lstParams.Add(New Othala.Common.OthalaDataParameter("@EmployeeFirstName", _EmployeeFirstName))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@EmployeeLastName", _EmployeeLastName))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@DateOfHire", _DateOfHire))

            If _DateTerminated > Date.MinValue Then lstParams.Add(New Othala.Common.OthalaDataParameter("@DateTerminated", _DateTerminated))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@EmployerID", _EmployerID))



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
            _id = CType(dr.Item("EmployeeId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("EmployeeID")) Then _id = CType(dr.Item("EmployeeID"), Integer)


        If Not IsDBNull(dr.Item("EmployeeFirstName")) Then _EmployeeFirstName = dr.Item("EmployeeFirstName").ToString

        If Not IsDBNull(dr.Item("EmployeeLastName")) Then _EmployeeLastName = dr.Item("EmployeeLastName").ToString

        If Not IsDBNull(dr.Item("DateOfHire")) Then _DateOfHire = CType(dr.Item("DateOfHire"), Date)

        If Not IsDBNull(dr.Item("DateTerminated")) Then _DateTerminated = CType(dr.Item("DateTerminated"), Date)

        If Not IsDBNull(dr.Item("EmployerID")) Then _EmployerID = CType(dr.Item("EmployerID"), Integer)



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


                Case Is = enmFields.EmployeeFirstName
                    Me.EmployeeFirstName = ur.OldValue

                Case Is = enmFields.EmployeeLastName
                    Me.EmployeeLastName = ur.OldValue

                Case Is = enmFields.DateOfHire
                    Me.DateOfHire = ur.OldValue

                Case Is = enmFields.DateTerminated
                    Me.DateTerminated = ur.OldValue

                Case Is = enmFields.EmployerID
                    Me.EmployerID = ur.OldValue



                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If

    End Sub
#End Region
End Class
