Public Class Form2
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub btn_cadastro_Click(sender As Object, e As EventArgs) Handles btn_cadastro.Click
        ' Realiza login: procura por usuário ou e-mail e compara hash da senha
        Dim userOrEmail = txt_user_name.Text.Trim()
        Dim senha = txt_senha.Text

        If String.IsNullOrEmpty(userOrEmail) OrElse userOrEmail = "Digite seu nome de usuario" Then
            MessageBox.Show("Informe o usuário ou e-mail.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Exit Sub
        End If
        If String.IsNullOrEmpty(senha) Then
            MessageBox.Show("Informe a senha.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Exit Sub
        End If

        If Not VerificarConexao() Then
            MessageBox.Show("Erro de conexão ao tentar logar.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Dim cmd As New ADODB.Command
            cmd.ActiveConnection = db
            cmd.CommandText = "SELECT usuario, nome, senha, is_admin FROM tb_usuarios WHERE usuario = ? OR email = ?"
            cmd.CommandType = ADODB.CommandTypeEnum.adCmdText

            cmd.Parameters.Append(cmd.CreateParameter("p1", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 100, userOrEmail))
            cmd.Parameters.Append(cmd.CreateParameter("p2", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 255, userOrEmail))

            If rs.State = 1 Then rs.Close()
            rs.Open(cmd)

            If rs.EOF Then
                MessageBox.Show("Usuário não encontrado.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                rs.Close()
                Exit Sub
            End If

            Dim storedHash As String = If(IsDBNull(rs.Fields("senha").Value), "", rs.Fields("senha").Value.ToString())
            Dim inputHash As String = HashSHA256(senha)

            If String.Compare(storedHash, inputHash, StringComparison.OrdinalIgnoreCase) <> 0 Then
                MessageBox.Show("Senha inválida.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                rs.Close()
                Exit Sub
            End If

            ' Login bem-sucedido: redirecionar conforme is_admin
            Dim isAdminVal As Integer = 0
            If Not IsDBNull(rs.Fields("is_admin").Value) Then
                Integer.TryParse(rs.Fields("is_admin").Value.ToString(), isAdminVal)
            End If

            ' Guarda usuário logado (opcional)
            userCheck = rs.Fields("usuario").Value.ToString()

            rs.Close()

            If isAdminVal = 1 Then
                Form3.Show()
                Me.Hide()
            Else
                Form5.Show()
                Me.Hide()
            End If

        Catch ex As Exception
            MsgBox("Erro ao efetuar login: " & ex.Message, MsgBoxStyle.Critical, "ERRO DE LOGIN")
        End Try
    End Sub
End Class