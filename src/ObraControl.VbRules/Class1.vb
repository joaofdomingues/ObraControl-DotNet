Public Class BudgetAlertEvaluator
    Public Shared Function EvaluateBudgetStatus(totalBudget As Decimal, currentSpent As Decimal, pendingInvoiceAmount As Decimal) As String
        If totalBudget <= 0D Then
            Return "INVALID_BUDGET"
        End If

        Dim projected As Decimal = currentSpent + pendingInvoiceAmount
        Dim ratio As Decimal = projected / totalBudget

        If ratio > 1.0D Then
            Return "EXCEEDED"
        ElseIf ratio >= 0.85D Then
            Return "WARNING_HIGH_USAGE"
        Else
            Return "OK"
        End If
    End Function
End Class
