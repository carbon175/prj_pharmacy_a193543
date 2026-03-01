Public Class frm_update_delete_customer_a193543
    Dim current_id As String
    Private Sub frm_update_delete_customer_a193543_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        refresh_grid()
        get_current_id()
        AddHandler grd_customers.CellClick, AddressOf grd_customers_CellClick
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
    Private Sub grd_customers_CellClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs)
        get_current_id()
    End Sub
    Private Sub btn_update_Click(sender As System.Object, e As System.EventArgs) Handles btn_update.Click
        Dim updateCommand As String = "UPDATE TBL_CUSTOMERS_A193543 SET " &
        "FLD_CUSTOMER_NAME='" & txt_name.Text & "', " &
        "FLD_AGE='" & txt_age.Text & "', " &
        "FLD_EMAIL='" & txt_email.Text & "', " &
        "FLD_ADDRESS='" & txt_address.Text & "', " &
        "FLD_PHONE_NO='" & txt_phone.Text & "' " &
        "WHERE FLD_CUSTOMER_ID='" & current_id & "'"

        run_sql_command(updateCommand)
        Beep()
        MsgBox("You have successfully updated the customer """ & current_id & """.")
        refresh_grid()
        clear_fields()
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
    Private Sub btn_delete_Click(sender As System.Object, e As System.EventArgs) Handles btn_delete.Click
        Dim delete_confirmation = MsgBox("Are you sure you would like to delete the customer """ & current_id & """?", MsgBoxStyle.YesNo)
        If delete_confirmation = MsgBoxResult.Yes Then
            run_sql_command("DELETE FROM TBL_CUSTOMERS_A193543 WHERE FLD_CUSTOMER_ID='" & current_id & "'")
            Beep()
            MsgBox("The customer """ & current_id & """ has been successfully deleted.")
            refresh_grid()
            clear_fields()
            get_current_id()
        End If
    End Sub
End Class
