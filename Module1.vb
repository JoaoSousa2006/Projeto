Module Module1
    ' Objetos de conexão e recordset
    Public db As New ADODB.Connection
    Public rs As New ADODB.Recordset
    Public rs0 As New ADODB.Recordset

    ' Variáveis públicas
    Public sql As String
    Public diretorio As String
    Public userCheck As String
    Public count As Integer

    ''' <summary>
    ''' Estabelece uma conexão com o banco de dados SQL Server.
    ''' </summary>
    Public Sub Conecta_banco()
        Try
            ' Se a conexão já estiver aberta, feche-a
            If db.State = 1 Then db.Close()

            ' String de conexão corrigida para SQL Server (localhost)
            ' Usando um tempo limite de conexão de 60 segundos
            db.Open("Provider=SQLOLEDB;Data Source=DESKTOP-JTK7OU4;Initial Catalog=listagem;trusted_connection=yes;Connect Timeout=60;")
        Catch ex As Exception
            ' Exibe uma mensagem de erro detalhada em caso de falha na conexão
            MsgBox("Erro ao conectar ao banco de dados: " & ex.Message, MsgBoxStyle.Critical, "ERRO DE CONEXÃO")
        End Try
    End Sub

    ''' <summary>
    ''' Verifica se a conexão com o banco de dados está aberta e a estabelece se não estiver.
    ''' </summary>
    ''' <returns>True se a conexão for bem-sucedida, False caso contrário.</returns>
    Public Function VerificarConexao() As Boolean
        If db.State = 0 Then
            Conecta_banco()
        End If
        Return db.State = 1 ' Retorna True se a conexão estiver aberta
    End Function

    ''' <summary>
    ''' Carrega dados da tabela de usuários com segurança, usando parâmetros para evitar SQL Injection.
    ''' </summary>
    ''' <param name="filtro">O texto usado para filtrar por nome do leitor, título do livro ou ISBN.</param>
    Sub Carregar_dados_usuarios(Optional filtro As String = "")
        If Not VerificarConexao() Then Exit Sub

        Dim sql_query As String = "SELECT nome, email, telefone, cpf, senha, CASE WHEN is_admin = 1 THEN 'Sim' ELSE 'Não' END AS is_admin FROM tb_usuarios"

        Dim cmd As New ADODB.Command
        cmd.ActiveConnection = db
        cmd.CommandType = ADODB.CommandTypeEnum.adCmdText

        If Not String.IsNullOrEmpty(filtro) Then
            sql_query &= " WHERE nome LIKE ? OR email LIKE ? OR cpf LIKE ? OR telefone LIKE ?"
            sql_query &= " ORDER BY cpf"
            cmd.CommandText = sql_query
            Dim paramValue As String = "%" & filtro & "%"

            cmd.Parameters.Append(cmd.CreateParameter("nome", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 255, paramValue))
            cmd.Parameters.Append(cmd.CreateParameter("email", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 255, paramValue))
            cmd.Parameters.Append(cmd.CreateParameter("cpf", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 255, paramValue))
            cmd.Parameters.Append(cmd.CreateParameter("telefone", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 255, paramValue))
            'cmd.Parameters.Append(cmd.CreateParameter("senha", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 255, paramValue))
        Else
            sql_query &= " ORDER BY cpf"
            cmd.CommandText = sql_query
        End If

        Try
            If rs.State = 1 Then rs.Close()
            rs.Open(cmd)

            With Form3.dgv_dados
                .Rows.Clear()
                .Columns.Clear()
                .Columns.Add("cpf", "CPF:")
                .Columns("cpf").ReadOnly = True
                .Columns.Add("nome", "NOME:")
                .Columns("nome").ReadOnly = True
                .Columns.Add("email", "E-MAIL:")
                .Columns("email").ReadOnly = True
                .Columns.Add("telefone", "TELEFONE:")
                .Columns("telefone").ReadOnly = True
                .Columns.Add("senha", "SENHA:")
                .Columns("senha").ReadOnly = True

                Dim btnEditar As New DataGridViewButtonColumn()
                btnEditar.Name = "btnEditar"
                btnEditar.HeaderText = "Editar"
                btnEditar.Text = "Editar"
                btnEditar.UseColumnTextForButtonValue = True
                .Columns.Add(btnEditar)

                Dim btnCol As New DataGridViewButtonColumn()
                btnCol.Name = "btnDelete"
                btnCol.HeaderText = "Excluir"
                btnCol.Text = "Excluir"
                btnCol.UseColumnTextForButtonValue = True
                .Columns.Add(btnCol)
            End With

            Do While Not rs.EOF
                Form3.dgv_dados.Rows.Add(
                    rs.Fields("cpf").Value,
                    rs.Fields("nome").Value,
                    rs.Fields("email").Value,
                    rs.Fields("telefone").Value,
                    rs.Fields("senha").Value
                )
                rs.MoveNext()
            Loop
        Catch ex As Exception
            MsgBox("Erro ao carregar dados de usuários: " & ex.Message, MsgBoxStyle.Critical, "ERRO DE DADOS")
        End Try
    End Sub


    ''' <summary>
    ''' Deleta um usuário pelo CPF com segurança.
    ''' </summary>
    ''' <param name="emprestimoId">O CPF do usuário a ser excluído.</param>
    Public Sub Deletar_emprestimo(ByVal emprestimoId As String)
        If Not VerificarConexao() Then Exit Sub

        Try
            Dim sql_delete As String = "DELETE FROM tb_usuarios WHERE cpf = ?"

            Dim cmd As New ADODB.Command
            cmd.ActiveConnection = db
            cmd.CommandText = sql_delete
            cmd.CommandType = ADODB.CommandTypeEnum.adCmdText

            cmd.Parameters.Append(cmd.CreateParameter("cpf", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 255, emprestimoId))

            cmd.Execute()

        Catch ex As Exception
            MsgBox("Erro ao deletar usuário: " & ex.Message, MsgBoxStyle.Critical, "ERRO AO DELETAR")
        End Try
    End Sub


    Sub Limpar_cadastro()
        ' Placeholder: função central pode ser implementada se necessário
    End Sub
    Sub Atualizar_usuario(ByVal cpf As String, ByVal nome As String, ByVal email As String, ByVal telefone As String)
        If Not VerificarConexao() Then Exit Sub

        Try
            Dim sql_update As String = "UPDATE tb_usuarios SET nome = ?, email = ?, telefone = ? WHERE cpf = ?"

            Dim cmd As New ADODB.Command
            cmd.ActiveConnection = db
            cmd.CommandText = sql_update
            cmd.CommandType = ADODB.CommandTypeEnum.adCmdText

            cmd.Parameters.Append(cmd.CreateParameter("p1", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 255, nome))
            cmd.Parameters.Append(cmd.CreateParameter("p2", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 255, email))
            cmd.Parameters.Append(cmd.CreateParameter("p3", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 50, telefone))
            cmd.Parameters.Append(cmd.CreateParameter("p4", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 50, cpf))

            cmd.Execute()
        Catch ex As Exception
            MsgBox("Erro ao atualizar usuário: " & ex.Message, MsgBoxStyle.Critical, "ERRO DE ATUALIZAÇÃO")
        End Try
    End Sub

    Public Function Inserir_usuario(ByVal nome As String, ByVal usuario As String, ByVal email As String, ByVal telefone As String, ByVal cpf As String, ByVal senhaPlain As String, Optional ByVal isAdmin As Integer = 0) As Boolean
        If Not VerificarConexao() Then Return False

        Try
            ' Verificar duplicados (cpf, usuario ou email)
            Dim cmdCheck As New ADODB.Command
            cmdCheck.ActiveConnection = db
            cmdCheck.CommandType = ADODB.CommandTypeEnum.adCmdText
            cmdCheck.CommandText = "SELECT COUNT(*) AS cnt FROM tb_usuarios WHERE cpf = ? OR [usuario] = ? OR email = ?"

            cmdCheck.Parameters.Append(cmdCheck.CreateParameter("cpf", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 50, cpf))
            cmdCheck.Parameters.Append(cmdCheck.CreateParameter("usuario", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 100, usuario))
            cmdCheck.Parameters.Append(cmdCheck.CreateParameter("email", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 255, email))

            If rs0.State = 1 Then rs0.Close()
            rs0.Open(cmdCheck)
            Dim cnt As Integer = 0
            If Not rs0.EOF Then
                cnt = Convert.ToInt32(rs0.Fields("cnt").Value)
            End If
            rs0.Close()

            If cnt > 0 Then
                MsgBox("CPF, usuário ou e-mail já cadastrado.", MsgBoxStyle.Exclamation, "DUPLICADO")
                Return False
            End If

            Dim senhaHash As String = HashSHA256(senhaPlain)

            Dim sql_insert As String = "INSERT INTO tb_usuarios (nome, usuario, email, telefone, cpf, senha, is_admin) VALUES (?,?,?,?,?,?,?)"

            Dim cmd As New ADODB.Command
            cmd.ActiveConnection = db
            cmd.CommandText = sql_insert
            cmd.CommandType = ADODB.CommandTypeEnum.adCmdText

            cmd.Parameters.Append(cmd.CreateParameter("p1", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 255, nome))
            cmd.Parameters.Append(cmd.CreateParameter("p2", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 100, usuario))
            cmd.Parameters.Append(cmd.CreateParameter("p3", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 255, email))
            cmd.Parameters.Append(cmd.CreateParameter("p4", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 50, telefone))
            cmd.Parameters.Append(cmd.CreateParameter("p5", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 50, cpf))
            cmd.Parameters.Append(cmd.CreateParameter("p6", ADODB.DataTypeEnum.adVarWChar, ADODB.ParameterDirectionEnum.adParamInput, 250, senhaHash))
            cmd.Parameters.Append(cmd.CreateParameter("p7", ADODB.DataTypeEnum.adInteger, ADODB.ParameterDirectionEnum.adParamInput, , isAdmin))

            ' Executa inserção; se não lançar exceção, assume sucesso
            cmd.Execute()

            Return True
        Catch ex As Exception
            MsgBox("Erro ao inserir usuário: " & ex.Message, MsgBoxStyle.Critical, "ERRO DE INSERÇÃO")
            Return False
        End Try
    End Function

    Public Function HashSHA256(ByVal input As String) As String
        Try
            Using sha As New System.Security.Cryptography.SHA256Managed()
                Dim bytes() As Byte = System.Text.Encoding.UTF8.GetBytes(input)
                Dim hash() As Byte = sha.ComputeHash(bytes)
                Dim sb As New System.Text.StringBuilder()
                For Each b As Byte In hash
                    sb.Append(b.ToString("x2"))
                Next
                Return sb.ToString()
            End Using
        Catch
            Return input
        End Try
    End Function

    Public Sub InicializarBanco(Optional ByVal recreate As Boolean = False)
        ' Cria/recria o banco "listagem", cria tabela tb_usuarios se não existir e insere registros iniciais.
        ' ATENÇÃO: recreate = True fará DROP DATABASE (perde dados).
        Dim masterConn As New ADODB.Connection
        Try
            ' Conecta ao master para criar/drop database
            masterConn.Open("Provider=SQLOLEDB;Data Source=DESKTOP-JTK7OU4;Initial Catalog=master;trusted_connection=yes;Connect Timeout=60;")

            If recreate Then
                ' Forçar single user para poder dropar se estiver em uso
                masterConn.Execute("IF DB_ID('listagem') IS NOT NULL BEGIN ALTER DATABASE [listagem] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [listagem]; END")
            End If

            ' Cria o banco se não existir
            masterConn.Execute("IF DB_ID('listagem') IS NULL BEGIN CREATE DATABASE [listagem]; END")

            ' Cria tabela e índices se não existirem; utiliza USE para executar no contexto do banco criado
            Dim createSql As String = ""
            createSql &= "USE [listagem];" & vbCrLf
            createSql &= "IF OBJECT_ID('dbo.tb_usuarios','U') IS NULL" & vbCrLf
            createSql &= "BEGIN" & vbCrLf
            createSql &= "CREATE TABLE dbo.tb_usuarios (" & vbCrLf
            createSql &= "    id_usuario INT IDENTITY(1,1) PRIMARY KEY," & vbCrLf
            createSql &= "    nome NVARCHAR(255) NULL," & vbCrLf
            createSql &= "    usuario NVARCHAR(100) NULL," & vbCrLf
            createSql &= "    email NVARCHAR(255) NULL," & vbCrLf
            createSql &= "    telefone NVARCHAR(50) NULL," & vbCrLf
            createSql &= "    cpf NVARCHAR(50) NULL," & vbCrLf
            createSql &= "    senha NVARCHAR(250) NULL," & vbCrLf
            createSql &= "    is_admin BIT NOT NULL DEFAULT(0)" & vbCrLf
            createSql &= ");" & vbCrLf
            createSql &= "CREATE UNIQUE INDEX UX_tb_usuarios_usuario ON dbo.tb_usuarios(usuario);" & vbCrLf
            createSql &= "CREATE UNIQUE INDEX UX_tb_usuarios_email ON dbo.tb_usuarios(email);" & vbCrLf
            createSql &= "CREATE UNIQUE INDEX UX_tb_usuarios_cpf ON dbo.tb_usuarios(cpf);" & vbCrLf
            createSql &= "END"

            masterConn.Execute(createSql)

            ' Inserir dados iniciais (somente se não existirem)
            Dim adminPassHash As String = HashSHA256("admin123")
            Dim userPassHash As String = HashSHA256("teste123")

            Dim seedSql As String = ""
            seedSql &= "USE [listagem];" & vbCrLf
            seedSql &= "IF NOT EXISTS (SELECT 1 FROM dbo.tb_usuarios WHERE usuario = 'admin')" & vbCrLf
            seedSql &= "BEGIN" & vbCrLf
            seedSql &= "INSERT INTO dbo.tb_usuarios (nome, usuario, email, telefone, cpf, senha, is_admin) VALUES " & vbCrLf
            seedSql &= "('Administrador','admin','admin@example.com','0000','00000000000','" & adminPassHash & "',1);" & vbCrLf
            seedSql &= "END" & vbCrLf
            seedSql &= "IF NOT EXISTS (SELECT 1 FROM dbo.tb_usuarios WHERE usuario = 'teste')" & vbCrLf
            seedSql &= "BEGIN" & vbCrLf
            seedSql &= "INSERT INTO dbo.tb_usuarios (nome, usuario, email, telefone, cpf, senha, is_admin) VALUES " & vbCrLf
            seedSql &= "('Usuário Teste','teste','teste@example.com','1111','11111111111','" & userPassHash & "',0);" & vbCrLf
            seedSql &= "END"

            masterConn.Execute(seedSql)

            masterConn.Close()

            ' Re-conecta ao banco de aplicação (listagem) para uso normal
            Conecta_banco()

            MsgBox("Inicialização do banco concluída.", MsgBoxStyle.Information, "Banco OK")
        Catch ex As Exception
            If masterConn.State = 1 Then masterConn.Close()
            MsgBox("Erro ao inicializar o banco: " & ex.Message, MsgBoxStyle.Critical, "ERRO DB")
        End Try
    End Sub
End Module