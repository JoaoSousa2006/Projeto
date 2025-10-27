<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btn_cadastro = New System.Windows.Forms.Button()
        Me.lbl_senha = New System.Windows.Forms.Label()
        Me.lbl_cpf = New System.Windows.Forms.Label()
        Me.lbl_telefone = New System.Windows.Forms.Label()
        Me.lbl_email = New System.Windows.Forms.Label()
        Me.lbl_user_name = New System.Windows.Forms.Label()
        Me.lbl_nome = New System.Windows.Forms.Label()
        Me.txt_senha = New System.Windows.Forms.TextBox()
        Me.txt_cpf = New System.Windows.Forms.TextBox()
        Me.txt_telefone = New System.Windows.Forms.TextBox()
        Me.txt_email = New System.Windows.Forms.TextBox()
        Me.txt_user_name = New System.Windows.Forms.TextBox()
        Me.txt_nome = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btn_cadastro
        '
        Me.btn_cadastro.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btn_cadastro.Font = New System.Drawing.Font("Calisto MT", 20.75!)
        Me.btn_cadastro.Location = New System.Drawing.Point(375, 384)
        Me.btn_cadastro.Name = "btn_cadastro"
        Me.btn_cadastro.Size = New System.Drawing.Size(363, 55)
        Me.btn_cadastro.TabIndex = 29
        Me.btn_cadastro.Text = "Salvar"
        Me.btn_cadastro.UseVisualStyleBackColor = False
        '
        'lbl_senha
        '
        Me.lbl_senha.AutoSize = True
        Me.lbl_senha.Font = New System.Drawing.Font("Calisto MT", 15.25!)
        Me.lbl_senha.Location = New System.Drawing.Point(562, 292)
        Me.lbl_senha.Name = "lbl_senha"
        Me.lbl_senha.Size = New System.Drawing.Size(77, 24)
        Me.lbl_senha.TabIndex = 23
        Me.lbl_senha.Text = "Senha: "
        Me.lbl_senha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbl_cpf
        '
        Me.lbl_cpf.AutoSize = True
        Me.lbl_cpf.Font = New System.Drawing.Font("Calisto MT", 15.25!)
        Me.lbl_cpf.Location = New System.Drawing.Point(33, 289)
        Me.lbl_cpf.Name = "lbl_cpf"
        Me.lbl_cpf.Size = New System.Drawing.Size(62, 24)
        Me.lbl_cpf.TabIndex = 24
        Me.lbl_cpf.Text = "CPF: "
        Me.lbl_cpf.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbl_telefone
        '
        Me.lbl_telefone.AutoSize = True
        Me.lbl_telefone.Font = New System.Drawing.Font("Calisto MT", 15.25!)
        Me.lbl_telefone.Location = New System.Drawing.Point(34, 236)
        Me.lbl_telefone.Name = "lbl_telefone"
        Me.lbl_telefone.Size = New System.Drawing.Size(100, 24)
        Me.lbl_telefone.TabIndex = 25
        Me.lbl_telefone.Text = "Telefone: "
        Me.lbl_telefone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbl_email
        '
        Me.lbl_email.AutoSize = True
        Me.lbl_email.Font = New System.Drawing.Font("Calisto MT", 15.25!)
        Me.lbl_email.Location = New System.Drawing.Point(564, 236)
        Me.lbl_email.Name = "lbl_email"
        Me.lbl_email.Size = New System.Drawing.Size(75, 24)
        Me.lbl_email.TabIndex = 26
        Me.lbl_email.Text = "Email: "
        Me.lbl_email.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbl_user_name
        '
        Me.lbl_user_name.AutoSize = True
        Me.lbl_user_name.Font = New System.Drawing.Font("Calisto MT", 15.25!)
        Me.lbl_user_name.Location = New System.Drawing.Point(563, 187)
        Me.lbl_user_name.Name = "lbl_user_name"
        Me.lbl_user_name.Size = New System.Drawing.Size(174, 24)
        Me.lbl_user_name.TabIndex = 27
        Me.lbl_user_name.Text = "Nome de usuário: "
        Me.lbl_user_name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbl_nome
        '
        Me.lbl_nome.AutoSize = True
        Me.lbl_nome.Font = New System.Drawing.Font("Calisto MT", 15.25!)
        Me.lbl_nome.Location = New System.Drawing.Point(33, 187)
        Me.lbl_nome.Name = "lbl_nome"
        Me.lbl_nome.Size = New System.Drawing.Size(77, 24)
        Me.lbl_nome.TabIndex = 28
        Me.lbl_nome.Text = "Nome: "
        Me.lbl_nome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txt_senha
        '
        Me.txt_senha.Location = New System.Drawing.Point(646, 293)
        Me.txt_senha.MaxLength = 30
        Me.txt_senha.Name = "txt_senha"
        Me.txt_senha.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txt_senha.Size = New System.Drawing.Size(342, 20)
        Me.txt_senha.TabIndex = 17
        '
        'txt_cpf
        '
        Me.txt_cpf.Location = New System.Drawing.Point(116, 290)
        Me.txt_cpf.MaxLength = 14
        Me.txt_cpf.Name = "txt_cpf"
        Me.txt_cpf.Size = New System.Drawing.Size(310, 20)
        Me.txt_cpf.TabIndex = 18
        Me.txt_cpf.Text = "Digite seu CPF"
        '
        'txt_telefone
        '
        Me.txt_telefone.Location = New System.Drawing.Point(140, 236)
        Me.txt_telefone.MaxLength = 21
        Me.txt_telefone.Name = "txt_telefone"
        Me.txt_telefone.Size = New System.Drawing.Size(286, 20)
        Me.txt_telefone.TabIndex = 19
        Me.txt_telefone.Text = "Digite seu telefone"
        '
        'txt_email
        '
        Me.txt_email.Location = New System.Drawing.Point(646, 236)
        Me.txt_email.MaxLength = 100
        Me.txt_email.Name = "txt_email"
        Me.txt_email.Size = New System.Drawing.Size(342, 20)
        Me.txt_email.TabIndex = 20
        Me.txt_email.Text = "Digite seu e-mail"
        '
        'txt_user_name
        '
        Me.txt_user_name.Location = New System.Drawing.Point(738, 187)
        Me.txt_user_name.MaxLength = 50
        Me.txt_user_name.Name = "txt_user_name"
        Me.txt_user_name.Size = New System.Drawing.Size(250, 20)
        Me.txt_user_name.TabIndex = 21
        Me.txt_user_name.Text = "Digite seu nome de usuario"
        '
        'txt_nome
        '
        Me.txt_nome.Location = New System.Drawing.Point(116, 188)
        Me.txt_nome.MaxLength = 100
        Me.txt_nome.Name = "txt_nome"
        Me.txt_nome.Size = New System.Drawing.Size(310, 20)
        Me.txt_nome.TabIndex = 22
        Me.txt_nome.Text = "Digite seu nome"
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calisto MT", 72.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(408, 43)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(300, 111)
        Me.Label1.TabIndex = 16
        Me.Label1.Text = "Editar"
        '
        'Form4
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1066, 520)
        Me.Controls.Add(Me.btn_cadastro)
        Me.Controls.Add(Me.lbl_senha)
        Me.Controls.Add(Me.lbl_cpf)
        Me.Controls.Add(Me.lbl_telefone)
        Me.Controls.Add(Me.lbl_email)
        Me.Controls.Add(Me.lbl_user_name)
        Me.Controls.Add(Me.lbl_nome)
        Me.Controls.Add(Me.txt_senha)
        Me.Controls.Add(Me.txt_cpf)
        Me.Controls.Add(Me.txt_telefone)
        Me.Controls.Add(Me.txt_email)
        Me.Controls.Add(Me.txt_user_name)
        Me.Controls.Add(Me.txt_nome)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form4"
        Me.Text = "Form4"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btn_cadastro As Button
    Friend WithEvents lbl_senha As Label
    Friend WithEvents lbl_cpf As Label
    Friend WithEvents lbl_telefone As Label
    Friend WithEvents lbl_email As Label
    Friend WithEvents lbl_user_name As Label
    Friend WithEvents lbl_nome As Label
    Friend WithEvents txt_senha As TextBox
    Friend WithEvents txt_cpf As TextBox
    Friend WithEvents txt_telefone As TextBox
    Friend WithEvents txt_email As TextBox
    Friend WithEvents txt_user_name As TextBox
    Friend WithEvents txt_nome As TextBox
    Friend WithEvents Label1 As Label
End Class
