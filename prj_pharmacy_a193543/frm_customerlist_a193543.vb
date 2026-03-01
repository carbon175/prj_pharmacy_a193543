Public Class frm_customerlist_a193543
    Dim current_id As String
    Dim mydatatable As New DataTable
    Private Sub frm_customerlist_a193543_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim myconnection As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DB_PHARMACY_A193543.accdb;Persist Security Info=False;"
        Dim mysql As String = "SELECT FLD_CUSTOMER_ID FROM TBL_CUSTOMERS_A193543 ORDER BY FLD_CUSTOMER_ID"
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        refresh_grid()
        get_current_id()

    End Sub
    Private Sub txt_search_TextChanged(sender As System.Object, e As System.EventArgs) Handles txt_search.TextChanged
        refresh_grid(txt_search.Text)

    End Sub

    Private Sub refresh_grid(Optional searchFilter As String = "")
        Dim mysql As String

        If String.IsNullOrEmpty(searchFilter) Then
            mysql = "SELECT * FROM TBL_CUSTOMERS_A193543 ORDER BY FLD_CUSTOMER_ID"
        Else
            mysql = $"SELECT * FROM TBL_CUSTOMERS_A193543 WHERE FLD_CUSTOMER_NAME LIKE '%{searchFilter}%' ORDER BY FLD_CUSTOMER_ID"
        End If

        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        grd_customers.DataSource = mydatatable
        get_current_id()
    End Sub
    Private Sub clear_fields()
        txt_id.Text = ""
        txt_name.Text = ""
        txt_phone.Text = ""
        txt_address.Text = ""
        txt_email.Text = ""
        txt_age.Text = ""
    End Sub
    Private Sub grd_customers_CellClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grd_customers.CellClick
        get_current_id()
    End Sub
    Private Sub get_current_id()
        If grd_customers.CurrentRow IsNot Nothing Then
            Dim current_row As Integer = grd_customers.CurrentRow.Index

            current_id = If(grd_customers(0, current_row).Value IsNot Nothing, grd_customers(0, current_row).Value.ToString(), "")
            txt_id.Text = current_id

            txt_name.Text = If(grd_customers(1, current_row).Value IsNot Nothing, grd_customers(1, current_row).Value.ToString(), "")
            txt_phone.Text = If(grd_customers(2, current_row).Value IsNot Nothing, grd_customers(2, current_row).Value.ToString(), "")
            txt_address.Text = If(grd_customers(3, current_row).Value IsNot Nothing, grd_customers(3, current_row).Value.ToString(), "")
            txt_email.Text = If(grd_customers(4, current_row).Value IsNot Nothing, grd_customers(4, current_row).Value.ToString(), "")
            txt_age.Text = If(grd_customers(5, current_row).Value IsNot Nothing, grd_customers(5, current_row).Value.ToString(), "")
        End If
    End Sub
End Class