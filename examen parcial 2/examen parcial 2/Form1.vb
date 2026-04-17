Public Class Form1

    Dim TotalClicks As Integer = 0
    Dim SegundosTranscurridos As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cant.Text = "Clicks totales: 0"
        tiempo.Text = "Tiempo activo: 00 : 00"

        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("Modo normal")
        ComboBox1.Items.Add("Boost x2")
        ComboBox1.Items.Add("Boost x3")
        ComboBox1.SelectedIndex = 0

        Timer1.Interval = 1000
        Timer1.Start()

        PictureBox1.Visible = False
        PictureBox2.Visible = False
    End Sub

    Private Sub btnSumarClic_Click(sender As Object, e As EventArgs) Handles btnSumarClic.Click

        Select Case ComboBox1.Text
            Case "Modo normal"
                TotalClicks += 1
            Case "Boost x2"
                TotalClicks += 2
            Case "Boost x3"
                TotalClicks += 3
        End Select

        cant.Text = "Clicks totales: " & TotalClicks.ToString()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

        If ComboBox1.Text = "Modo normal" Then
            PictureBox1.Visible = False
            PictureBox2.Visible = False
        ElseIf ComboBox1.Text = "Boost x2" Then
            PictureBox1.Visible = True
            PictureBox2.Visible = False
        ElseIf ComboBox1.Text = "Boost x3" Then
            PictureBox1.Visible = False
            PictureBox2.Visible = True
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        SegundosTranscurridos += 1

        Dim m As Integer = SegundosTranscurridos \ 60
        Dim s As Integer = SegundosTranscurridos Mod 60

        tiempo.Text = String.Format("Tiempo activo: {0:D2} : {1:D2}", m, s)
    End Sub
End Class

