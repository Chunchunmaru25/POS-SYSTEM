Public Class PrintOrder

    Private Sub PrintOrder_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSet2.tblorder' table. You can move, or remove it, as needed.
        Me.tblorderTableAdapter.Fill(Me.DataSet2.tblorder)

        Me.ReportViewer1.RefreshReport()
    End Sub
End Class