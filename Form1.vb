Imports System.Runtime.InteropServices
Public Class Form1
    <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As Integer, lParam As String) As Int32
    End Function

    Private Const EM_SETCUEBANNER As Integer = &H1501

    Private Sub SetPlaceholder(textBox As TextBox, placeholder As String)
        SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, placeholder)
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetPlaceholder(txt_nome, "Digite seu nome")
        SetPlaceholder(txt_user_name, "Digite seu nome de usuário")
        SetPlaceholder(txt_email, "Digite seu e-mail")
        SetPlaceholder(txt_telefone, "Digite seu telefone")
        SetPlaceholder(txt_cpf, "Digite seu CPF")
        SetPlaceholder(txt_senha, "Digite sua senha")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form2.Show()
        Me.Hide()
    End Sub

    Private Sub btn_cadastro_Click(sender As Object, e As EventArgs) Handles btn_cadastro.Click
        ' Leitura dos campos
        Dim nome = txt_nome.Text.Trim()
        Dim usuario = txt_user_name.Text.Trim()
        Dim email = txt_email.Text.Trim()
        Dim telefone = txt_telefone.Text.Trim()
        Dim cpf = txt_cpf.Text.Trim()
        Dim senha = txt_senha.Text

        ' Validações básicas
        If String.IsNullOrEmpty(nome) OrElse nome = "" Then
            MessageBox.Show("Informe o nome.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Exit Sub
        End If
        If String.IsNullOrEmpty(usuario) OrElse usuario = "" Then
            MessageBox.Show("Informe o nome de usuário.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Exit Sub
        End If
        If String.IsNullOrEmpty(email) OrElse email = "" OrElse Not email.Contains("@") Then
            MessageBox.Show("Informe um e-mail válido.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Exit Sub
        End If
        If String.IsNullOrEmpty(telefone) OrElse telefone = "" Then
            MessageBox.Show("Informe o telefone.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Exit Sub
        End If
        If String.IsNullOrEmpty(cpf) OrElse cpf = "" Then
            MessageBox.Show("Informe o CPF.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Exit Sub
        End If
        If String.IsNullOrEmpty(senha) Then
            MessageBox.Show("Informe a senha.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Exit Sub
        End If

        Try
            Dim ok As Boolean = Inserir_usuario(nome, usuario, email, telefone, cpf, senha, 0)
            If ok Then
                MsgBox("Usuário Cadastrado", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Aviso")
                Carregar_dados_usuarios()
                Limpar_cadastro()
            Else
                ' A função Inserir_usuario já mostra mensagem de duplicado ou erro
            End If
        Catch ex As Exception
            MsgBox($"Erro ao cadastrar usuário. Código de erro: [{ex.Message}]", MsgBoxStyle.Critical, "Erro")
        End Try

    End Sub
End Class
