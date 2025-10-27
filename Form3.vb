Public Class Form3
    Private Sub btn_filtrar_Click(sender As Object, e As EventArgs) Handles btn_filtrar.Click, Button1.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles Me.Load
        Conecta_banco()
        Carregar_dados_usuarios()
        AjustarColunasDeBotao()
    End Sub

    Private Sub txt_busca_TextChanged(sender As Object, e As EventArgs) Handles txt_busca.TextChanged
        Carregar_dados_usuarios(txt_busca.Text)
        AjustarColunasDeBotao()
    End Sub

    Private Sub AjustarColunasDeBotao()
        ' Ajusta apenas se a coluna existir e for do tipo botão
        If dgv_dados.Columns.Contains("btnEditar") Then
            Dim c = dgv_dados.Columns("btnEditar")
            If TypeOf c Is DataGridViewButtonColumn Then
                DirectCast(c, DataGridViewButtonColumn).UseColumnTextForButtonValue = False
            End If
        End If

        If dgv_dados.Columns.Contains("btnDelete") Then
            Dim c2 = dgv_dados.Columns("btnDelete")
            If TypeOf c2 Is DataGridViewButtonColumn Then
                DirectCast(c2, DataGridViewButtonColumn).UseColumnTextForButtonValue = False
            End If
        End If

        ' Inicializa o texto dos botões por célula (somente se a célula for DataGridViewButtonCell)
        For Each r As DataGridViewRow In dgv_dados.Rows
            If dgv_dados.Columns.Contains("btnEditar") AndAlso TypeOf dgv_dados.Columns("btnEditar") Is DataGridViewButtonColumn Then
                Dim cell = TryCast(r.Cells("btnEditar"), DataGridViewButtonCell)
                If cell IsNot Nothing AndAlso cell.Value Is Nothing Then cell.Value = "Editar"
            End If

            If dgv_dados.Columns.Contains("btnDelete") AndAlso TypeOf dgv_dados.Columns("btnDelete") Is DataGridViewButtonColumn Then
                Dim cell2 = TryCast(r.Cells("btnDelete"), DataGridViewButtonCell)
                If cell2 IsNot Nothing AndAlso cell2.Value Is Nothing Then cell2.Value = "Excluir"
            End If
        Next
    End Sub

    Private Sub dgv_dados_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_dados.CellContentClick
        If e.RowIndex < 0 Or e.ColumnIndex < 0 Then Exit Sub

        Dim dgv = DirectCast(sender, DataGridView)
        Dim colName = dgv.Columns(e.ColumnIndex).Name
        Dim row = dgv.Rows(e.RowIndex)

        If colName = "btnEditar" Then
            Dim btnCell = DirectCast(row.Cells("btnEditar"), DataGridViewButtonCell)

            If Not (row.Tag IsNot Nothing AndAlso row.Tag.ToString() = "edit") Then
                ' Entrar em modo de edição: habilitar células (exceto CPF e colunas de botão)
                For i As Integer = 0 To row.Cells.Count - 1
                    Dim col = dgv.Columns(i)
                    If TypeOf col Is DataGridViewButtonColumn Then Continue For
                    If col.Name = "cpf" Then
                        row.Cells(i).ReadOnly = True ' CPF permanece chave imutável
                    Else
                        row.Cells(i).ReadOnly = False
                    End If
                Next

                row.Tag = "edit"
                btnCell.Value = "Salvar"

                ' Posicionar foco no primeiro campo editável
                For i As Integer = 0 To row.Cells.Count - 1
                    If Not TypeOf dgv.Columns(i) Is DataGridViewButtonColumn AndAlso dgv.Columns(i).Name <> "cpf" Then
                        dgv.CurrentCell = row.Cells(i)
                        dgv.BeginEdit(True)
                        Exit For
                    End If
                Next

            Else
                ' Salvar alterações: ler valores e chamar rotina de update
                Try
                    Dim cpfVal = If(row.Cells("cpf").Value, "").ToString().Trim()
                    Dim nomeVal = If(row.Cells("nome").Value, "").ToString().Trim()
                    Dim emailVal = If(row.Cells("email").Value, "").ToString().Trim()
                    Dim telVal = If(row.Cells("telefone").Value, "").ToString().Trim()

                    If String.IsNullOrEmpty(cpfVal) Then
                        MessageBox.Show("CPF inválido. Não é possível salvar.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    Atualizar_usuario(cpfVal, nomeVal, emailVal, telVal)

                    ' Voltar células para ReadOnly e sair do modo edição
                    For i As Integer = 0 To row.Cells.Count - 1
                        Dim col = dgv.Columns(i)
                        If TypeOf col Is DataGridViewButtonColumn Then Continue For
                        row.Cells(i).ReadOnly = True
                    Next

                    row.Tag = Nothing
                    btnCell.Value = "Editar"

                    MessageBox.Show("Registro atualizado com sucesso.", "Atualizado", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Erro ao salvar: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If

        ElseIf colName = "btnDelete" Then
            ' Excluir
            Dim cpfVal = If(row.Cells("cpf").Value, "").ToString()
            If String.IsNullOrEmpty(cpfVal) Then Exit Sub

            If MessageBox.Show("Deseja excluir o usuário com CPF " & cpfVal & "?", "Confirmar exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Deletar_emprestimo(cpfVal)
                Carregar_dados_usuarios(txt_busca.Text)
                AjustarColunasDeBotao()
            End If
        End If
    End Sub
End Class