Public Class Form1
    Private Sub DateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DateToolStripMenuItem.Click
        Label1.Text = DateString
        Timer1.Enabled = False
    End Sub

    Private Sub TimeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TimeToolStripMenuItem.Click
        Label1.Text = TimeString

        Timer1.Enabled = True

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label1.Text = TimeString
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub الوقتالحاليToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles الوقتالحاليToolStripMenuItem.Click
        Label1.Text = Hour(Now).ToString()
        Timer1.Enabled = False
    End Sub

    Private Sub NowToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NowToolStripMenuItem.Click
        Label1.Text = Now()
        Timer1.Enabled = False
    End Sub

    Private Sub MonthdateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MonthdateToolStripMenuItem.Click
        Label1.Text = Month(Now).ToString()
        Timer1.Enabled = False
    End Sub


    Private Sub YeardataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles YeardataToolStripMenuItem.Click
        Label1.Text = Year(Now).ToString
        Timer1.Enabled = False
    End Sub



    Private Sub WeekdayToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WeekdayToolStripMenuItem.Click
        Label1.Text = Weekday(Now).ToString()
        Timer1.Enabled = False
    End Sub

    Private Sub SeconddataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SeconddataToolStripMenuItem.Click
        Label1.Text = Second(Now).ToString()
        Timer1.Enabled = False
    End Sub

    Private Sub MiinutedataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MiinutedataToolStripMenuItem.Click
        Label1.Text = Minute(Now).ToString()
        Timer1.Enabled = False
    End Sub
End Class
