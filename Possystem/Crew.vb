Imports System.Data.SqlClient

Public Class Crewform


    Private Sub Form3_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim sqlcon As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlcon.Open()

        Dim delrec As New SqlDataAdapter("delete from tblorder WHERE ItemName LIKE 'TOTAL'", sqlcon)
        Dim deltable As New DataTable
        delrec.Fill(deltable)

        Dim addcomand As SqlCommand = New SqlCommand("INSERT INTO tblorder  (ItemName, Total)  SELECT  'TOTAL', SUM(Total) FROM tblorder", sqlcon)
        addcomand.ExecuteNonQuery()

        Dim refresh3 As New SqlDataAdapter("select * from tblorder order by ItemID desc", sqlcon)
        Dim tablerefresh3 As New DataTable
        refresh3.Fill(tablerefresh3)
        dgv2.DataSource = tablerefresh3

        Dim refresh1 As New SqlDataAdapter("select * from tblitems order by ItemID", sqlcon)
        Dim tablerefresh1 As New DataTable
        refresh1.Fill(tablerefresh1)
        dgv1.DataSource = tablerefresh1

        Dim refresh2 As New SqlDataAdapter("select * from tblorder order by ItemID desc", sqlcon)
        Dim tablerefresh2 As New DataTable
        refresh2.Fill(tablerefresh2)
        dgv2.DataSource = tablerefresh2
        out.Hide()


    End Sub

    Private Sub additem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles additem.Click
        Dim sqlcon As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlcon.Open()

        Dim addcommand As SqlCommand = New SqlCommand("insert into tblorder(ItemID,ItemName,Category,Price)" & "select * from tblitems where ItemID like'" & order.Text & "'" & "update tblorder set TransactionID='" & transacid.Text & "', Quantity='" & quantity.Text & "', Date='" & datetime.Text & "' where ItemID LIKE '" & order.Text & "'" & "update tblorder set Total = Quantity * Price" & " UPDATE tblorder SET Total = (SELECT SUM(Total) from tblorder) WHERE ItemName LIKE 'TOTAL'" & " UPDATE tblorder SET TransactionID ='" & transacid.Text & "'WHERE ItemName LIKE 'TOTAL'", sqlcon)
        addcommand.ExecuteNonQuery()

        Dim refresh As New SqlDataAdapter("select * from tblorder order by ItemID desc", sqlcon)
        Dim tablerefresh As New DataTable
        refresh.Fill(tablerefresh)
        dgv2.DataSource = tablerefresh
    End Sub

    Private Sub removeitem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles removeitem.Click
        Dim sqldelete As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqldelete.Open()


        Dim ans As String
        ans = MsgBox("Do you want to delete this ITEM?!", vbYesNo, "Record Deletion")
        If ans = vbYes Then
            Dim delrec As New SqlDataAdapter("delete from tblorder where ItemID like'" & order.Text & "'" & " UPDATE tblorder SET Total = (SELECT SUM(Total) from tblorder) - Total WHERE ItemName LIKE 'TOTAL'", sqldelete)
            Dim deltable As New DataTable
            delrec.Fill(deltable)

        ElseIf ans = vbNo Then
            Me.Show()
        End If

        Dim refresh As New SqlDataAdapter("select * from tblorder order by ItemID desc", sqldelete)
        Dim tablerefresh As New DataTable
        refresh.Fill(tablerefresh)
        dgv2.DataSource = tablerefresh
    End Sub

    Private Sub selectitem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles selectitem.Click
        Dim sqlselect As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlselect.Open()

        Dim look As String
        look = InputBox("Enter ItemID:", "Item Select")
        Dim search As New SqlDataAdapter("select * from tblorder where ItemID like'" & look & "'", sqlselect)
        Dim table As New DataTable
        search.Fill(table)


        If table.Rows.Count > 0 Then
            MsgBox("Item Found!", , "Select Item")
            order.Text = table.Rows(0).Item("ItemID")
            quantity.Text = table.Rows(0).Item("Quantity")
            dgv2.DataSource = table
        End If

  
    End Sub

    Private Sub editorder_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles editorder.Click
        Dim sqledit As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqledit.Open()

        Dim edit As New SqlDataAdapter("update tblorder set itemID='" & order.Text & "', Quantity='" & quantity.Text & "'" & " where ItemID LIKE'" & order.Text & "'" & "update tblorder set Total = Quantity * Price" & " UPDATE tblorder SET Total = (SELECT SUM(Total) from tblorder) WHERE ItemName LIKE 'TOTAL'", sqledit)
        Dim update As New DataSet
        edit.Fill(update)
        MsgBox("Item Updated!", , "Update Item")

        Dim refresh As New SqlDataAdapter("select * from tblorder order by ItemID desc", sqledit)
        Dim tablerefresh As New DataTable
        refresh.Fill(tablerefresh)
        dgv2.DataSource = tablerefresh
    End Sub


    Private Sub print_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles printo.Click
        Dim sqlcon As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlcon.Open()

        Dim addcommand As SqlCommand = New SqlCommand("insert into tblarchive(TransactionID,ItemID,ItemName,Category,Quantity,Price,Total,Date)" & "select TransactionID,ItemID,ItemName,Category,Quantity,Price,Total,Date from tblorder", sqlcon)
        addcommand.ExecuteNonQuery()

        PrintOrder.Show()

        Dim delrec As New SqlDataAdapter("delete from tblorder where ItemID >= 1" & " UPDATE tblorder SET Total = (SELECT SUM(Total) from tblorder) - Total WHERE ItemName LIKE 'TOTAL'", sqlcon)
        Dim deltable As New DataTable
        delrec.Fill(deltable)

        Dim refresh As New SqlDataAdapter("select * from tblorder order by ItemID desc", sqlcon)
        Dim tablerefresh As New DataTable
        refresh.Fill(tablerefresh)
        dgv2.DataSource = tablerefresh



    End Sub

    Private Sub close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles out.Click
        Dim sqlcon As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlcon.Open()

        Dim delrec As New SqlDataAdapter("delete from tblorder", sqlcon)
        Dim deltable As New DataTable
        delrec.Fill(deltable)

        Me.Close()


    End Sub

    Private Sub logout2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles logout2.Click
        Dim sqlcon As New SqlConnection("data source=ASH; initial catalog=Pos; user id=sa; password=1234")
        sqlcon.Open()

        Dim delrec As New SqlDataAdapter("delete from tblorder", sqlcon)
        Dim deltable As New DataTable
        delrec.Fill(deltable)

        Environment.Exit(0)
    End Sub
End Class
