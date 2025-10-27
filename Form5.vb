Public Class Form5
    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Se não houver usuário logado, exibe mensagem padrão
        If String.IsNullOrEmpty(userCheck) Then
            Label1.Text = "Bem-vindo(a),"
            Label2.Text = "Nome: -"
            Label3.Text = "Email: -"
            Label4.Text = "CPF: -"
            Label5.Text = "Telefone: -"
            Exit Sub
        End If

        ' Garante conexão
        If Not VerificarConexao() Then
            MessageBox.Show("Não foi possível conectar ao banco para carregar dados do usuário.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Dim cmd As New ADODB.Command
            cmd.ActiveConnection = db
            cmd.CommandType = ADODB.CommandTypeEnum.adCmdText
            cmd.CommandText = "SELECT nome, email, telefone, cpf FROM tb_usuarios WHERE usuario = ? OR email = ?"

            cmd.Parameters.Append(cmd.CreateParameter("p1", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 100, userCheck))
            cmd.Parameters.Append(cmd.CreateParameter("p2", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 255, userCheck))

            If rs.State = 1 Then rs.Close()
            rs.Open(cmd)

            If rs.EOF Then
                ' Usuário não encontrado
                Label1.Text = "Bem-vindo(a),"
                Label2.Text = "Nome: -"
                Label3.Text = "Email: -"
                Label4.Text = "CPF: -"
                Label5.Text = "Telefone: -"
                rs.Close()
                Exit Sub
            End If

            Dim nome As String = If(IsDBNull(rs.Fields("nome").Value), "", rs.Fields("nome").Value.ToString())
            Dim email As String = If(IsDBNull(rs.Fields("email").Value), "", rs.Fields("email").Value.ToString())
            Dim telefone As String = If(IsDBNull(rs.Fields("telefone").Value), "", rs.Fields("telefone").Value.ToString())
            Dim cpf As String = If(IsDBNull(rs.Fields("cpf").Value), "", rs.Fields("cpf").Value.ToString())

            ' Preenche UI
            Label1.Text = "Bem-vindo(a), " & nome
            Label2.Text = "Nome: " & nome
            Label3.Text = "Email: " & email
            Label4.Text = "CPF: " & cpf
            Label5.Text = "Telefone: " & telefone

            rs.Close()
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar dados do usuário: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            If rs.State = 1 Then rs.Close()
        End Try
    End Sub
End Class