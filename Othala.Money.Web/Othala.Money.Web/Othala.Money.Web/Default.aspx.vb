Imports Othala.Money.Interfaces

Public Class _Default
	Inherits HomeBasePage

	Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
		If AuthUser IsNot Nothing Then   'set by HomeBasePage
			Response.Redirect("~/Summary", True)
		End If

		Page.MetaKeywords = "account, money, savings, debt, budget, easy, simple, credit card, checking, investment, spending, banking"
		Page.MetaDescription = "Othala Money is a complete, easy to use application for personal money management. " +
			"With Othala Money, you can manage bank accounts, investments, loans, credit cards, and more across multiple institutions. " +
			"It presents a simple to understand approach for managing personal and household finances and budgeting for people who are " +
			"not accountants or spreadsheet gurus in an intuitive manner that similar applications lack." +
			"It brings together banking, budgeting, investing, and planning in one place. " +
			"You can easily create and follow a detailed budget plan based around their cash flow and pay schedule rather than being weekly or monthly based. " +
			"You can also set up accounts for your bills and other expenses allowing you to always know exactly how much you owe and to whom. " +
			"Othala Money also keeps track of automatic payments and sends out reminders when they are due and alerts you to possible overdrafts before it happens. " +
			"It uses a subscription-based, cloud-hosted service and offers all new users the first two months FREE as well as other incentives."
	End Sub
End Class