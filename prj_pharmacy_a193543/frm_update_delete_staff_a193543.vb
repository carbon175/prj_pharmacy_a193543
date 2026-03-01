Public Class frm_update_delete_staff_a193543
    Dim current_id As String
    Private Sub frm_update_delete_staff_a193543_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        refresh_grid()
        get_current_id()
    End Sub
    Private Sub txt_search_TextChanged(sender As System.Object, e As System.EventArgs) Handles txt_search.TextChanged
        refresh_grid(txt_search.Text)

    End Sub
    Private Sub refresh_grid(Optional searchFilter As String = "")
        Dim mysql As String

        If String.IsNullOrEmpty(searchFilter) Then
            mysql = "SELECT * FROM TBL_STAFF_A193543 ORDER BY FLD_STAFF_ID"
        Else
            mysql = $"SELECT * FROM TBL_STAFF_A193543 WHERE FLD_STAFF_NAME LIKE '%{searchFilter}%' ORDER BY FLD_STAFF_ID"
        End If

        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        grd_staffs.DataSource = mydatatable
        get_current_id()
    End Sub
    Private Sub clear_fields()
        txt_id.Text = ""
        txt_name.Text = ""
        txt_position.Text = ""
        txt_salary.Text = ""
    End Sub
    Private Sub grd_staffs_CellClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grd_staffs.CellClick
        get_current_id()
    End Sub

    Private Sub get_current_id()
        If grd_staffs.CurrentRow IsNot Nothing Then
            Dim current_row As Integer = grd_staffs.CurrentRow.Index

            current_id = If(grd_staffs(0, current_row).Value IsNot Nothing, grd_staffs(0, current_row).Value.ToString(), "")
            txt_id.Text = current_id

            txt_name.Text = If(grd_staffs(1, current_row).Value IsNot Nothing, grd_staffs(1, current_row).Value.ToString(), "")
            txt_position.Text = If(grd_staffs(2, current_row).Value IsNot Nothing, grd_staffs(2, current_row).Value.ToString(), "")
            txt_salary.Text = If(grd_staffs(3, current_row).Value IsNot Nothing, grd_staffs(3, current_row).Value.ToString(), "")
        End If
    End Sub
    Private Sub btn_delete_Click(sender As System.Object, e As System.EventArgs) Handles btn_delete.Click
        Dim delete_confirmation = MsgBox("Are you sure you would like to delete the staff """ & current_id & """?", MsgBoxStyle.YesNo)
        If delete_confirmation = MsgBoxResult.Yes Then
            run_sql_command("DELETE FROM TBL_STAFF_A193543 WHERE FLD_STAFF_ID='" & current_id & "'")
            Beep()
            MsgBox("The staff """ & current_id & """ has been successfully deleted.")
            refresh_grid()
            clear_fields()
            get_current_id()
        End If
    End Sub
    Private Sub btn_update_Click(sender As System.Object, e As System.EventArgs) Handles btn_update.Click
        Dim updateCommand As String = "UPDATE TBL_STAFF_A193543 SET " &
        "FLD_STAFF_NAME='" & txt_name.Text & "', " &
        "FLD_POSITION='" & txt_position.Text & "', " &
        "FLD_SALARY='" & txt_salary.Text.ToString & "' " &
        "WHERE FLD_STAFF_ID='" & current_id & "'"

        run_sql_command(updateCommand)
        Beep()
        MsgBox("You have successfully updated the staff """ & current_id & """.")
        refresh_grid()
        clear_fields()
        get_current_id()
    End Sub

End Class

