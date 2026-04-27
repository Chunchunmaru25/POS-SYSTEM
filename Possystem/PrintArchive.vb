Public Class PrintArchive

    Private Sub PrintArchive_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSet3.tblarchive' table. You can move, or remove it, as needed.
        Me.tblarchiveTableAdapter.Fill(Me.DataSet3.tblarchive)

        Me.ReportViewer1.RefreshReport()
    End Sub
End Class