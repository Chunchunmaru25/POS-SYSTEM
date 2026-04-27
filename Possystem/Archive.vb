Imports System.Data.SqlClient

Public Class Archive

    Private Sub Archive_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim sqlcon As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlcon.Open()


        Dim refresh4 As New SqlDataAdapter("select * from tblarchive order by TransactionID, ItemID desc", sqlcon)
        Dim tablerefresh4 As New DataTable
        refresh4.Fill(tablerefresh4)
        dgv3.DataSource = tablerefresh4


    End Sub

    Private Sub transacsearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles transacsearch.Click
        Dim sqlsearch As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlsearch.Open()

        Dim look As String
        look = InputBox("Enter Transaction ID:", "Transaction Search")
        Dim search As New SqlDataAdapter("select * from tblarchive where TransactionID like'" & look & "' order by TransactionID, ItemID desc", sqlsearch)
        Dim table As New DataTable
        search.Fill(table)
        dgv3.DataSource = table

        If table.Rows.Count > 0 Then
            MsgBox("Item Found!", , "Search Item")
            transac.Text = table.Rows(0).Item("TransactionID")
            dgv3.DataSource = table

        End If

    End Sub

    Private Sub transacprint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles transacprint.Click
        Dim sqlcon As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlcon.Open()

        PrintArchive.Show()

        Dim refresh4 As New SqlDataAdapter("select * from tblarchive order by TransactionID, ItemID desc", sqlcon)
        Dim tablerefresh4 As New DataTable
        refresh4.Fill(tablerefresh4)
        dgv3.DataSource = tablerefresh4

    End Sub

    Private Sub transacremove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles transacremove.Click
        Dim sqldelete As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqldelete.Open()


        Dim ans As String
        ans = MsgBox("Do you want to delete this ITEM?!", vbYesNo, "Record Deletion")
        If ans = vbYes Then
            Dim delrec As New SqlDataAdapter("delete from tblarchive where TransactionID like'" & transac.Text & "'", sqldelete)
            Dim deltable As New DataTable
            delrec.Fill(deltable)

        ElseIf ans = vbNo Then
            Me.Show()
        End If

        Dim refresh As New SqlDataAdapter("select * from tblarchive", sqldelete)
        Dim tablerefresh As New DataTable
        refresh.Fill(tablerefresh)
        dgv3.DataSource = tablerefresh
    End Sub

    Private Sub out2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles out2.Click
 
        Me.Close()
    End Sub
End Class