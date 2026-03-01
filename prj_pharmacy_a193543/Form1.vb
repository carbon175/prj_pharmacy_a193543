Public Class frm_mainmenu_a193543
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frm_operation_product_a193543.Show()
        Me.Hide()
    End Sub
    Private Sub Button1_MouseHover(sender As Object, e As EventArgs) Handles Button1.MouseHover

        Button1.BackColor = Color.LightSeaGreen
    End Sub
    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave

        Button1.BackColor = Color.White
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        frm_operation_staff_a193543.Show()
        Me.Hide()
    End Sub
    Private Sub Button4_MouseHover(sender As Object, e As EventArgs) Handles Button4.MouseHover

        Button4.BackColor = Color.LightSeaGreen
    End Sub
    Private Sub Button4_MouseLeave(sender As Object, e As EventArgs) Handles Button4.MouseLeave

        Button4.BackColor = Color.White
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        frm_operation_customer_a193543.Show()
        Me.Hide()
    End Sub
    Private Sub Button5_MouseHover(sender As Object, e As EventArgs) Handles Button5.MouseHover

        Button5.BackColor = Color.LightSeaGreen
    End Sub
    Private Sub Button5_MouseLeave(sender As Object, e As EventArgs) Handles Button5.MouseLeave

        Button5.BackColor = Color.White
    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        frm_orderinfo_a193543.Show()
    End Sub
    Private Sub Button6_MouseHover(sender As Object, e As EventArgs) Handles Button6.MouseHover

        Button6.BackColor = Color.LightSeaGreen
    End Sub
    Private Sub Button6_MouseLeave(sender As Object, e As EventArgs) Handles Button6.MouseLeave

        Button6.BackColor = Color.White
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        MsgBox("GoodBye!")
        Application.Exit()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs)
        form_insertproduct_a193543.Show()
        Me.Hide()
    End Sub


End Class
