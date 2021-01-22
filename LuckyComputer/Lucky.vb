Public Class Lucky
    Dim me_widht As Integer, me_height As Integer
    Private Sub Lucky_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Left = -4
        Me.Top = -4
        Me.Width = My.Computer.Screen.Bounds.Width + 8
        Me.Height = My.Computer.Screen.Bounds.Height + 8
    End Sub
    Private Sub Lucky_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        red = 0
        green = 127
        blue = 255
        a_red = 20
        a_green = 20
        a_blue = -20
        time = 220
        move_object = 0
        name_object = 0
        me_widht = Me.Width
        me_height = Me.Height
        Dim pic_box_computer_face As New PictureBox
        pic_box_computer_face.Width = 240
        pic_box_computer_face.Height = 240
        pic_box_computer_face.Left = me_widht / 2 - 100
        pic_box_computer_face.Top = me_height / 2 - 100
        pic_box_computer_face.Image = My.Resources.Весёлый_компьютер_1
        pic_box_computer_face.SizeMode = PictureBoxSizeMode.StretchImage
        pic_box_computer_face.Name = "ComputerFase"
        pic_box_computer_face.Show()
        Me.Controls.Add(pic_box_computer_face)
        Array.Resize(create_computer_fase, 0)
        Array.Resize(create_shape, 0)
        Array.Resize(move_position, 1)
        Array.Resize(files_name, 0)
        Array.Resize(create_name_object, 0)
        For Each i As String In IO.Directory.GetFiles(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "*.lnk")
            Array.Resize(files_name, files_name.Length + 1)
            i = My.Computer.FileSystem.GetFileInfo(i).Name
            files_name(files_name.Length - 1) = Mid(i, 1, i.LastIndexOf("."))
        Next
        Main_Timer.Start()
        My.Computer.Audio.Play(My.Resources.Oppa_Gangnam_Style, AudioPlayMode.Background)
        Me.Cursor = New Cursor(Main.CursorLC)
        My.Computer.Keyboard.SendKeys("Space")
        Me.Activate()
        End_Timer.Start()
    End Sub
    Dim red, green, blue, a_red, a_green, a_blue As Short, create_computer_fase() As Integer, create_shape() As Integer, time As Short = 220, move_position() As Short, move_object As Integer = 0, files_name() As String, name_object As Integer, create_name_object() As Integer
    Private Sub End_Timer_Tick(sender As Object, e As EventArgs) Handles End_Timer.Tick
        If time = 0 Then
            My.Computer.Audio.Stop()
            Main_Timer.Stop()
            End_Timer.Stop()
            Main.tostart = 0
            Main.have_opened_party = True
            Intro.Close()
            Me.Close()
        Else
            time -= 1
        End If
    End Sub
    Private Sub Main_Timer_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Main_Timer.Tick
        Main_Timer.Stop()
        If red + a_red <= 0 Then
            a_red = 20
        ElseIf red + a_red >= 255 Then
            a_red = -20
        End If
        If green + a_green <= 0 Then
            a_green = 20
        ElseIf green + a_green >= 255 Then
            a_green = -20
        End If
        If blue + a_blue <= 0 Then
            a_blue = 20
        ElseIf blue + a_blue >= 255 Then
            a_blue = -20
        End If
        red += a_red
        green += a_green
        blue += a_blue
        Me.BackColor = Color.FromArgb(red, green, blue)
        If create_computer_fase.Length < 4 Then
            Dim r As New Random
            If create_computer_fase.Length = 0 Then
                Array.Resize(create_computer_fase, 1)
                create_computer_fase(0) = r.Next(100, 280)
            ElseIf create_computer_fase.Length = 1 Then
                Array.Resize(create_computer_fase, 2)
                create_computer_fase(1) = r.Next(me_widht - create_computer_fase(0))
            ElseIf create_computer_fase.Length = 2 Then
                Array.Resize(create_computer_fase, 3)
                create_computer_fase(2) = r.Next(me_height - create_computer_fase(0))
            ElseIf create_computer_fase.Length = 3 Then
                Array.Resize(create_computer_fase, 4)
                create_computer_fase(3) = r.Next(6)
            End If
        Else
            Dim r_computer_face As New Random
            If r_computer_face.Next(200) = 85 And Int(Main.Processor_Working.NextValue) < 75 Then
                Dim pic_box_computer_face As New PictureBox
                pic_box_computer_face.Width = create_computer_fase(0)
                pic_box_computer_face.Height = create_computer_fase(0)
                pic_box_computer_face.Left = create_computer_fase(1)
                pic_box_computer_face.Top = create_computer_fase(2)
                Select Case create_computer_fase(3)
                    Case 0 : pic_box_computer_face.Image = My.Resources.Весёлый_компьютер_1
                    Case 1 : pic_box_computer_face.Image = My.Resources.Весёлый_компьютер_2
                    Case 2 : pic_box_computer_face.Image = My.Resources.Весёлый_компьютер_3
                    Case 3 : pic_box_computer_face.Image = My.Resources.Весёлый_компьютер_4
                    Case 4 : pic_box_computer_face.Image = My.Resources.Весёлый_компьютер_5
                    Case 5 : pic_box_computer_face.Image = My.Resources.Весёлый_компьютер_6
                End Select
                pic_box_computer_face.SizeMode = PictureBoxSizeMode.StretchImage
                pic_box_computer_face.Name = "ComputerFase"
                pic_box_computer_face.Show()
                Me.Controls.Add(pic_box_computer_face)
                Array.Resize(create_computer_fase, 0)
            End If
        End If
        If create_shape.Length < 5 Then
            Dim r As New Random
            If create_shape.Length = 0 Then
                Array.Resize(create_shape, 1)
                create_shape(0) = r.Next(100, 280)
            ElseIf create_shape.Length = 1 Then
                Array.Resize(create_shape, 2)
                create_shape(1) = r.Next(100, 280)
            ElseIf create_shape.Length = 2 Then
                Array.Resize(create_shape, 3)
                create_shape(2) = r.Next(me_widht - create_shape(0))
            ElseIf create_shape.Length = 3 Then
                Array.Resize(create_shape, 4)
                create_shape(3) = r.Next(me_height - create_shape(1))
            ElseIf create_shape.Length = 4 Then
                Array.Resize(create_shape, 5)
                create_shape(4) = r.Next(4)
            End If
        Else
            Dim r_shape As New Random
            If r_shape.Next(100) = 25 And Int(Main.Processor_Working.NextValue) < 85 Then
                Dim picture_box_shape As New PictureBox
                Dim bitmap As New Bitmap(create_shape(0), create_shape(1)), gr As Graphics = Graphics.FromImage(bitmap)
                Dim pen As New Pen(Brushes.Black), brush As New Drawing.SolidBrush(Color.Black)
                pen.Color = Color.FromArgb(red, green, blue)
                brush.Color = Color.FromArgb(red, green, blue)
                pen.Width = 4
                picture_box_shape.Left = create_shape(2)
                picture_box_shape.Top = create_shape(3)
                Select Case create_shape(4)
                    Case 0
                        gr.DrawEllipse(pen, 0, 0, create_shape(0), create_shape(1))
                        picture_box_shape.Image = bitmap
                    Case 1
                        gr.DrawRectangle(pen, 0, 0, create_shape(0), create_shape(1))
                        picture_box_shape.Image = bitmap
                    Case 2
                        gr.FillEllipse(brush, 0, 0, create_shape(0), create_shape(1))
                        picture_box_shape.Image = bitmap
                    Case 3
                        gr.FillRectangle(brush, 0, 0, create_shape(0), create_shape(1))
                        picture_box_shape.Image = bitmap
                End Select
                picture_box_shape.SizeMode = PictureBoxSizeMode.AutoSize
                picture_box_shape.Name = "Shape"
                picture_box_shape.Show()
                Me.Controls.Add(picture_box_shape)
                Array.Resize(create_shape, 0)
            End If
        End If
        If Controls.Item(move_object).Name = "Shape" Or Controls.Item(move_object).Name = "ComputerFase" Or Controls.Item(move_object).Name = "LuckyProgramm" Then
            Array.Resize(move_position, Controls.Count)
            Select Case move_position(move_object) '8 - Верх, 1 - Низ, 2 - Лево, 3 - Право, 4 - Верх Лево, 5 - Верх Право, 6 - Низ Лево, 7 - Низ Право
                Case 0
                    Dim r As New Random
                    move_position(move_object) = r.Next(1, 9)
                Case 1
                    If Controls.Item(move_object).Top > me_height - 20 - Controls.Item(move_object).Height Then
                        Dim r As New Random
                        While move_position(move_object) = 1 Or move_position(move_object) = 6 Or move_position(move_object) = 7
                            move_position(move_object) = r.Next(1, 9)
                        End While
                    Else
                        Controls.Item(move_object).Top += 10
                    End If
                    If move_object = Controls.Count - 1 Then
                        move_object = 0
                    Else
                        move_object += 1
                    End If
                Case 2
                    If Controls.Item(move_object).Left < 20 Then
                        Dim r As New Random
                        While move_position(move_object) = 2 Or move_position(move_object) = 4 Or move_position(move_object) = 6
                            move_position(move_object) = r.Next(1, 9)
                        End While
                    Else
                        Controls.Item(move_object).Left -= 10
                    End If
                    If move_object = Controls.Count - 1 Then
                        move_object = 0
                    Else
                        move_object += 1
                    End If
                Case 3
                    If Controls.Item(move_object).Left > me_widht - 20 - Controls.Item(move_object).Width Then
                        Dim r As New Random
                        While move_position(move_object) = 3 Or move_position(move_object) = 5 Or move_position(move_object) = 7
                            move_position(move_object) = r.Next(1, 9)
                        End While
                    Else
                        Controls.Item(move_object).Left += 10
                    End If
                    If move_object = Controls.Count - 1 Then
                        move_object = 0
                    Else
                        move_object += 1
                    End If
                Case 4
                    If Controls.Item(move_object).Top < 20 Then
                        Dim r As New Random
                        While move_position(move_object) = 4 Or move_position(move_object) = 8 Or move_position(move_object) = 2 Or move_position(move_object) = 5 Or move_position(move_object) = 6
                            move_position(move_object) = r.Next(1, 9)
                        End While
                    Else
                        Controls.Item(move_object).Top -= 10
                    End If
                    If Controls.Item(move_object).Left < 20 Then
                        Dim r As New Random
                        While move_position(move_object) = 4 Or move_position(move_object) = 8 Or move_position(move_object) = 2 Or move_position(move_object) = 5 Or move_position(move_object) = 6
                            move_position(move_object) = r.Next(1, 9)
                        End While
                    Else
                        Controls.Item(move_object).Left -= 10
                    End If
                    If move_object = Controls.Count - 1 Then
                        move_object = 0
                    Else
                        move_object += 1
                    End If
                Case 5
                    If Controls.Item(move_object).Top < 20 Then
                        Dim r As New Random
                        While move_position(move_object) = 8 Or move_position(move_object) = 3 Or move_position(move_object) = 4 Or move_position(move_object) = 5 Or move_position(move_object) = 7
                            move_position(move_object) = r.Next(1, 9)
                        End While
                    Else
                        Controls.Item(move_object).Top -= 10
                    End If
                    If Controls.Item(move_object).Left > me_widht - 20 - Controls.Item(move_object).Width Then
                        Dim r As New Random
                        While move_position(move_object) = 8 Or move_position(move_object) = 3 Or move_position(move_object) = 4 Or move_position(move_object) = 5 Or move_position(move_object) = 7
                            move_position(move_object) = r.Next(1, 9)
                        End While
                    Else
                        Controls.Item(move_object).Left += 10
                    End If
                    If move_object = Controls.Count - 1 Then
                        move_object = 0
                    Else
                        move_object += 1
                    End If
                Case 6
                    If Controls.Item(move_object).Top > me_height - 20 - Controls.Item(move_object).Height Then
                        Dim r As New Random
                        While move_position(move_object) = 1 Or move_position(move_object) = 2 Or move_position(move_object) = 4 Or move_position(move_object) = 6 Or move_position(move_object) = 7
                            move_position(move_object) = r.Next(1, 9)
                        End While
                    Else
                        Controls.Item(move_object).Top += 10
                    End If
                    If Controls.Item(move_object).Left < 20 Then
                        Dim r As New Random
                        While move_position(move_object) = 1 Or move_position(move_object) = 2 Or move_position(move_object) = 4 Or move_position(move_object) = 6 Or move_position(move_object) = 7
                            move_position(move_object) = r.Next(1, 9)
                        End While
                    Else
                        Controls.Item(move_object).Left -= 10
                    End If
                    If move_object = Controls.Count - 1 Then
                        move_object = 0
                    Else
                        move_object += 1
                    End If
                Case 7
                    If Controls.Item(move_object).Top > me_height - 20 - Controls.Item(move_object).Height Then
                        Dim r As New Random
                        While move_position(move_object) = 1 Or move_position(move_object) = 3 Or move_position(move_object) = 5 Or move_position(move_object) = 6 Or move_position(move_object) = 7
                            move_position(move_object) = r.Next(1, 9)
                        End While
                    Else
                        Controls.Item(move_object).Top += 10
                    End If
                    If Controls.Item(move_object).Left > me_widht - 20 - Controls.Item(move_object).Width Then
                        Dim r As New Random
                        While move_position(move_object) = 1 Or move_position(move_object) = 3 Or move_position(move_object) = 5 Or move_position(move_object) = 6 Or move_position(move_object) = 7
                            move_position(move_object) = r.Next(1, 9)
                        End While
                    Else
                        Controls.Item(move_object).Left += 10
                    End If
                    If move_object = Controls.Count - 1 Then
                        move_object = 0
                    Else
                        move_object += 1
                    End If
                Case 8
                    If Controls.Item(move_object).Top < 20 Then
                        Dim r As New Random
                        While move_position(move_object) = 8 Or move_position(move_object) = 4 Or move_position(move_object) = 5
                            move_position(move_object) = r.Next(1, 9)
                        End While
                    Else
                        Controls.Item(move_object).Top -= 10
                    End If
                    If move_object = Controls.Count - 1 Then
                        move_object = 0
                    Else
                        move_object += 1
                    End If
            End Select
        End If
        If files_name.Length > name_object Then
            If create_name_object.Length < 2 Then
                Dim r As New Random
                If create_name_object.Length = 0 Then
                    Array.Resize(create_name_object, 1)
                    create_name_object(0) = r.Next(me_widht - files_name(name_object).Length * 17)
                ElseIf create_name_object.Length = 1 Then
                    Array.Resize(create_name_object, 2)
                    create_name_object(1) = r.Next(me_height - 68)
                End If
            Else
                Dim picture_box_shape As New PictureBox
                Dim brush As New Drawing.SolidBrush(Color.Black), font As New Font("Lucida Sans", 20)
                brush.Color = Color.FromArgb(red, green, blue)
                picture_box_shape.Left = create_name_object(0)
                picture_box_shape.Top = create_name_object(1)
                Dim r As New Random
                Select Case r.Next(2)
                    Case 0
                        Dim bitmap_name As New Bitmap(files_name(name_object).Length * 17, 68), gr As Graphics = Graphics.FromImage(bitmap_name)
                        gr.FillEllipse(brush, 0, 0, files_name(name_object).Length * 17, 68)
                        gr.DrawString(files_name(name_object), font, Brushes.Black, 8, 22)
                        picture_box_shape.Image = bitmap_name
                    Case 1
                        Dim bitmap_name As New Bitmap(files_name(name_object).Length * 16, 34), gr As Graphics = Graphics.FromImage(bitmap_name)
                        gr.FillRectangle(brush, 0, 0, files_name(name_object).Length * 16, 34)
                        gr.DrawString(files_name(name_object), font, Brushes.Black, 1, 1)
                        picture_box_shape.Image = bitmap_name
                End Select
                picture_box_shape.SizeMode = PictureBoxSizeMode.AutoSize
                picture_box_shape.Name = "LuckyProgramm"
                picture_box_shape.Show()
                Me.Controls.Add(picture_box_shape)
                name_object += 1
                Array.Resize(create_name_object, 0)
            End If
        End If
        Main_Timer.Start()
    End Sub
End Class
