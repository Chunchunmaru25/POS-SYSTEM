Imports System.Data.SqlClient

Public Class Login

    Private Sub enter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles enter.Click
        Dim sqlcon As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlcon.Open()

        Dim secusearch As New SqlDataAdapter("select * from tblsecurity where username like'" & user.Text & "'and password like'" & pass.Text & "'", sqlcon)
        Dim table As New DataTable
        secusearch.Fill(table)


        If table.Rows.Count > 0 Then
            If user.Text = "crew" And pass.Text = "crew" Then
                Crewform.Show()
                Me.Hide()
            End If

            If table.Rows.Count > 0 Then
                If user.Text = "admin" And pass.Text = "admin" Then
                    Admin.Show()
                    Me.Hide()
                End If
            End If

        Else
            MsgBox("Wrong username or password!")
            Me.Show()

        End If




    End Sub
    Private Sub close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles close.Click
        Environment.Exit(0)
    End Sub

End Class