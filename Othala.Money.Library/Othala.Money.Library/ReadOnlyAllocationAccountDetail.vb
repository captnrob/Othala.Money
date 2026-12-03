

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyAllocationAccountDetail
	Inherits OthalaReadOnlyBusinessBase
	Implements IReadOnlyAllocationAccountDetail



	Private _AllocationAccountID As Integer
	Private _AllocationDate As Date
	Private _AllocationAmount As Double

	Private _UserID As Integer

	Public Sub New(iUserId As Integer)
		MyBase.New()
		_UserID = iUserId
		Me._loadSpName = "AllocationAccountDetail_Get"

		_AllocationAccountID = 0
		_AllocationDate = Date.MinValue
		_AllocationAmount = 0

	End Sub
	Public Sub New(ByVal dr As DataRow, iUserId As Integer)
		MyBase.New()
		_UserID = iUserId
		_AllocationAccountID = 0
		_AllocationDate = Date.MinValue
		_AllocationAmount = 0


		Me._loadSpName = "AllocationAccountDetail_Get"
		LoadData(dr)
	End Sub
	Public Sub New(ByVal ds As DataSet, iUserId As Integer)
		MyBase.New()
		_UserID = iUserId
		_AllocationAccountID = 0
		_AllocationDate = Date.MinValue
		_AllocationAmount = 0

		Me._loadSpName = "AllocationAccountDetail_Get"
		LoadData(ds)
	End Sub

	Public ReadOnly Property AllocationAccountDetailID() As Integer Implements Interfaces.IReadOnlyAllocationAccountDetail.AllocationAccountDetailID
		Get
			Return _id
		End Get
	End Property

	Public ReadOnly Property AllocationAccountID() As Integer Implements Interfaces.IReadOnlyAllocationAccountDetail.AllocationAccountID
		Get
			Return _AllocationAccountID
		End Get
	End Property

	Public ReadOnly Property AllocationDate() As Date Implements Interfaces.IReadOnlyAllocationAccountDetail.AllocationDate
		Get
			Return _AllocationDate
		End Get
	End Property

	Public ReadOnly Property AllocationAmount() As Double Implements Interfaces.IReadOnlyAllocationAccountDetail.AllocationAmount
		Get
			Return _AllocationAmount
		End Get
	End Property


	Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
		If ds.Tables.Count > 0 Then
			For Each dr As DataRow In ds.Tables(0).Rows
				If Not IsDBNull(dr.Item("AllocationAccountDetailId")) Then
					If Me._id = 0 Then
						LoadData(dr)
					End If

				End If
			Next
		End If

	End Sub
	Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

		If Not IsDBNull(dr.Item("AllocationAccountDetailID")) Then _id = CType(dr.Item("AllocationAccountDetailID"), Integer)

		If Not IsDBNull(dr.Item("AllocationAccountID")) Then _AllocationAccountID = CType(dr.Item("AllocationAccountID"), Integer)

		If Not IsDBNull(dr.Item("AllocationDate")) Then _AllocationDate = CType(dr.Item("AllocationDate"), Date)

		If Not IsDBNull(dr.Item("AllocationAmount")) Then _AllocationAmount = CType(dr.Item("AllocationAmount"), Double)
		


	End Sub


End Class
