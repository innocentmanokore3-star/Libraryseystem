Public Class frmNavigation
    Private Sub btnbooks_Click(sender As Object, e As EventArgs) Handles btnbooks.Click
        Dim frm As New frmBooks()
        Dim fr As New frmNavigation()
        frm.ShowDialog()
        fr.Hide()
    End Sub

    Private Sub btnmembers_Click(sender As Object, e As EventArgs) Handles btnmembers.Click
        Dim frm As New frmMembers()
        Dim fr As New frmNavigation()
        frm.ShowDialog()
        fr.Hide()
    End Sub

    Private Sub btnreturn_Click(sender As Object, e As EventArgs) Handles btnreturn.Click
        Dim frm As New frmreturns()
        Dim fr As New frmNavigation()
        frm.ShowDialog()
        fr.Hide()

    End Sub

    Private Sub btnreports_Click(sender As Object, e As EventArgs) Handles btnreports.Click
        Dim frm As New frmReports()
        Dim fr As New frmNavigation()
        frm.ShowDialog()
        fr.Hide()
    End Sub

    Private Sub btnsettings_Click(sender As Object, e As EventArgs) Handles btnsettings.Click
        Dim frm As New frmSettings()
        Dim fr As New frmNavigation()
        frm.ShowDialog()
        fr.Hide()
    End Sub
End Class
