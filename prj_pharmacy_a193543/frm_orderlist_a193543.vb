Public Class frm_orderlist_a193543
    Private Sub frm_orderlist_a193543_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim myconnection As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DB_PHARMACY_A193543.accdb;Persist Security Info=False;"
        Dim mysql As String = "SELECT * FROM TBL_ORDERDETAILS_A193543"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        grd_orders.DataSource = mydatatable
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        frm_orderinfo_a193543.Show()
        Me.Hide()
    End Sub
    Private Sub btn_back_MouseHover(sender As Object, e As EventArgs) Handles btn_back.MouseHover

        btn_back.BackColor = Color.Red
    End Sub
    Private Sub btn_back_MouseLeave(sender As Object, e As EventArgs) Handles btn_back.MouseLeave

        btn_back.BackColor = Color.White
    End Sub
End Class