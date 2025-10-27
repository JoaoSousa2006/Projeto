<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Me.lbl_email = New System.Windows.Forms.Label()
        Me.lbl_user_name = New System.Windows.Forms.Label()
        Me.txt_senha = New System.Windows.Forms.TextBox()
        Me.txt_email = New System.Windows.Forms.TextBox()
        Me.txt_user_name = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btn_cadastro
        '
        Me.btn_cadastro.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btn_cadastro.Font = New System.Drawing.Font("Calisto MT", 20.75!)
        Me.btn_cadastro.Location = New System.Drawing.Point(375, 360)
        Me.btn_cadastro.Name = "btn_cadastro"
        Me.btn_cadastro.Size = New System.Drawing.Size(363, 55)
        Me.btn_cadastro.TabIndex = 29
        Me.btn_cadastro.Text = "Login"
        Me.btn_cadastro.UseVisualStyleBackColor = False
        '
        'lbl_senha
        '
        Me.lbl_senha.AutoSize = True
        Me.lbl_senha.Font = New System.Drawing.Font("Calisto MT", 15.25!)
        Me.lbl_senha.Location = New System.Drawing.Point(314, 291)
        Me.lbl_senha.Name = "lbl_senha"
        Me.lbl_senha.Size = New System.Drawing.Size(77, 24)
        Me.lbl_senha.TabIndex = 23
        Me.lbl_senha.Text = "Senha: "
        Me.lbl_senha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbl_email
        '
        Me.lbl_email.AutoSize = True
        Me.lbl_email.Font = New System.Drawing.Font("Calisto MT", 15.25!)
        Me.lbl_email.Location = New System.Drawing.Point(316, 235)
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
        Me.lbl_user_name.Location = New System.Drawing.Point(315, 186)
        Me.lbl_user_name.Name = "lbl_user_name"
        Me.lbl_user_name.Size = New System.Drawing.Size(174, 24)
        Me.lbl_user_name.TabIndex = 27
        Me.lbl_user_name.Text = "Nome de usuário: "
        Me.lbl_user_name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txt_senha
        '
        Me.txt_senha.Location = New System.Drawing.Point(398, 292)
        Me.txt_senha.MaxLength = 30
        Me.txt_senha.Name = "txt_senha"
        Me.txt_senha.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txt_senha.Size = New System.Drawing.Size(386, 20)
        Me.txt_senha.TabIndex = 17
        '
        'txt_email
        '
        Me.txt_email.Location = New System.Drawing.Point(398, 235)
        Me.txt_email.MaxLength = 100
        Me.txt_email.Name = "txt_email"
        Me.txt_email.Size = New System.Drawing.Size(386, 20)
        Me.txt_email.TabIndex = 20
        Me.txt_email.Text = "Digite seu e-mail"
        '
        'txt_user_name
        '
        Me.txt_user_name.Location = New System.Drawing.Point(495, 190)
        Me.txt_user_name.MaxLength = 50
        Me.txt_user_name.Name = "txt_user_name"
        Me.txt_user_name.Size = New System.Drawing.Size(289, 20)
        Me.txt_user_name.TabIndex = 21
        Me.txt_user_name.Text = "Digite seu nome de usuario"
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calisto MT", 72.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(408, 43)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(289, 111)
        Me.Label1.TabIndex = 16
        Me.Label1.Text = "Login"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Button1.Font = New System.Drawing.Font("Calisto MT", 20.75!)
        Me.Button1.Location = New System.Drawing.Point(375, 421)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(363, 55)
        Me.Button1.TabIndex = 29
        Me.Button1.Text = "Cadastrar"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1066, 520)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btn_cadastro)
        Me.Controls.Add(Me.lbl_senha)
        Me.Controls.Add(Me.lbl_email)
        Me.Controls.Add(Me.lbl_user_name)
        Me.Controls.Add(Me.txt_senha)
        Me.Controls.Add(Me.txt_email)
        Me.Controls.Add(Me.txt_user_name)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form2"
        Me.Text = "Form2"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btn_cadastro As Button
    Friend WithEvents lbl_senha As Label
    Friend WithEvents lbl_email As Label
    Friend WithEvents lbl_user_name As Label
    Friend WithEvents txt_senha As TextBox
    Friend WithEvents txt_email As TextBox
    Friend WithEvents txt_user_name As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
End Class
