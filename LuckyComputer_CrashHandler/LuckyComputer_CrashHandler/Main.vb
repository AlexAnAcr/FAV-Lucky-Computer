Public Class Main
    Dim way As String = Application.StartupPath & "/cr.tmp", data() As String = IO.File.ReadAllLines(Application.StartupPath & "/Set.ini"), not_answer As Short = 0
    Private Sub Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Left = -200
    End Sub
    Private Sub Main_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Crash.Start()
    End Sub
    Private Sub Crash_Tick(sender As Object, e As EventArgs) Handles Crash.Tick
        If My.Computer.FileSystem.ReadAllText(way) = "LC_answer" Then
            My.Computer.FileSystem.WriteAllText(way, "LC_CH_answer", False)
            not_answer = 0
        ElseIf My.Computer.FileSystem.ReadAllText(way) = "LC_CH_answer" Then
            If not_answer = 8 Then
                If Process.GetProcessesByName(data(0)).Length > 0 Then
                    Process.GetProcessesByName(data(0))(0).Kill()
                End If
                My.Computer.FileSystem.WriteAllText(way, "LC_res", False)
                Shell("RunDLL32.exe shell32.dll, ShellExec_RunDLL " & Application.StartupPath & "\" & data(0) & ".exe")
            Else
                not_answer += 1
            End If
        End If
    End Sub
End Class
