Imports System.Data.SqlClient

Public Class Admin

    Public Sub save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles save.Click
        Dim sqlcon As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlcon.Open()

        Dim addcommand As SqlCommand = New SqlCommand("insert into tblitems" & "(ItemID,ItemName,Category,Price)" & "values (@itemid,@itemname,@category,@price)", sqlcon)
        addcommand.Parameters.Add(New SqlParameter("@itemid", SqlDbType.Int)).Value = itemid.Text
        addcommand.Parameters.Add(New SqlParameter("@itemname", SqlDbType.Text)).Value = itemname.Text
        addcommand.Parameters.Add(New SqlParameter("@category", SqlDbType.Text)).Value = category.Text
        addcommand.Parameters.Add(New SqlParameter("@price", SqlDbType.Int)).Value = price.Text
        addcommand.ExecuteNonQuery()

        MsgBox("Saved!")

        Dim refresh As New SqlDataAdapter("select * from tblitems order by ItemID", sqlcon)
        Dim tablerefresh As New DataTable
        refresh.Fill(tablerefresh)
        dgv1.DataSource = tablerefresh

    End Sub

    Private Sub search_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles search.Click
        Dim sqlsearch As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlsearch.Open()

        Dim look As String
        look = InputBox("Enter ItemID:", "Item Search")
        Dim search As New SqlDataAdapter("select * from tblitems where ItemID like'" & look & "'", sqlsearch)
        Dim table As New DataTable
        search.Fill(table)

        If table.Rows.Count > 0 Then
            MsgBox("Item Found!", , "Search Item")
            itemid.Text = table.Rows(0).Item("ItemID")
            itemname.Text = table.Rows(0).Item("ItemName")
            category.Text = table.Rows(0).Item("Category")
            price.Text = table.Rows(0).Item("Price")

            dgv1.DataSource = table
        End If
    End Sub

    Private Sub edit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles edit.Click
        Dim sqledit As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqledit.Open()

        Dim edit As New SqlDataAdapter("update tblitems set itemID='" & itemid.Text & "', itemName='" & itemname.Text & "', Category='" & category.Text & "', Price='" & price.Text & "'" & " where itemid LIKE '" & itemid.Text & "'", sqledit)
        Dim update As New DataSet
        edit.Fill(update)
        MsgBox("Item Updated!", , "Update Item")

        Dim refresh As New SqlDataAdapter("select * from tblitems order by ItemID", sqledit)
        Dim tablerefresh As New DataTable
        refresh.Fill(tablerefresh)
        dgv1.DataSource = tablerefresh
    End Sub


    Private Sub delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles delete.Click
        Dim sqldelete As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqldelete.Open()

        Dim ans As String
        ans = MsgBox("Do you want to delete this ITEM?!", vbYesNo, "Record Deletion")
        If ans = vbYes Then
            Dim delrec As New SqlDataAdapter("delete from tblitems where ItemID like'" & itemid.Text & "'", sqldelete)
            Dim deltable As New DataTable
            delrec.Fill(deltable)

        ElseIf ans = vbNo Then
            Me.Show()
        End If

        Dim refresh As New SqlDataAdapter("select * from tblitems order by ItemID", sqldelete)
        Dim tablerefresh As New DataTable
        refresh.Fill(tablerefresh)
        dgv1.DataSource = tablerefresh

    End Sub

    Private Sub print_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles printi.Click
        Dim sqlcon As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlcon.Open()

        PrintItems.Show()
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim sqlcon As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlcon.Open()

        Dim refresh As New SqlDataAdapter("select * from tblitems order by ItemID", sqlcon)
        Dim tablerefresh As New DataTable
        refresh.Fill(tablerefresh)
        dgv1.DataSource = tablerefresh
    End Sub

    Private Sub show_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles crew.Click
        Dim sqlcon As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlcon.Open()


        Crewform.Show()
        Crewform.logout2.Hide()
        Crewform.out.Show()


    End Sub

    Private Sub transac_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles transac.Click
        Dim sqlcon As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlcon.Open()

        Archive.Show()

    End Sub

    Private Sub logout_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles logout.Click
        Environment.Exit(0)

    End Sub
End Class
