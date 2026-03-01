Public Class frm_operation_customer_a193543
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frm_insert_customer_a193543.Show()

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        frm_customerlist_a193543.Show()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        frm_update_delete_customer_a193543.Show()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        frm_update_delete_customer_a193543.Show()

    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        frm_mainmenu_a193543.Show()
        Me.Hide()
    End Sub
    Private Sub btn_back_MouseHover(sender As Object, e As EventArgs) Handles btn_back.MouseHover

        btn_back.BackColor = Color.Red
    End Sub
    Private Sub btn_back_MouseLeave(sender As Object, e As EventArgs) Handles btn_back.MouseLeave

        btn_back.BackColor = Color.White
    End Sub

    Private Sub frm_operation_customer_a193543_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class