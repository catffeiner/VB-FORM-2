<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        txtTrabajador = New TextBox()
        ComboBoxPlanes = New ComboBox()
        txtCantPlanes = New TextBox()
        CheckBoxIGSS = New CheckBox()
        CheckBoxIRTRA = New CheckBox()
        CheckBoxISR = New CheckBox()
        ListBoxResultados = New ListBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        MenuStrip1 = New MenuStrip()
        CalcularToolStripMenuItem = New ToolStripMenuItem()
        LimpiarToolStripMenuItem = New ToolStripMenuItem()
        LimpiarListboxToolStripMenuItem = New ToolStripMenuItem()
        SalirToolStripMenuItem = New ToolStripMenuItem()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("STIX Two Text", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(204, 75)
        Label1.Name = "Label1"
        Label1.Size = New Size(393, 36)
        Label1.TabIndex = 0
        Label1.Text = "FUNERARIA EL ÚLTIMO ADIÓS"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtTrabajador
        ' 
        txtTrabajador.Location = New Point(231, 166)
        txtTrabajador.Name = "txtTrabajador"
        txtTrabajador.Size = New Size(271, 23)
        txtTrabajador.TabIndex = 1
        ' 
        ' ComboBoxPlanes
        ' 
        ComboBoxPlanes.FormattingEnabled = True
        ComboBoxPlanes.Items.AddRange(New Object() {"Platinum", "Oro", "Ejecutivo"})
        ComboBoxPlanes.Location = New Point(231, 222)
        ComboBoxPlanes.Name = "ComboBoxPlanes"
        ComboBoxPlanes.Size = New Size(271, 23)
        ComboBoxPlanes.TabIndex = 2
        ' 
        ' txtCantPlanes
        ' 
        txtCantPlanes.Location = New Point(231, 277)
        txtCantPlanes.Name = "txtCantPlanes"
        txtCantPlanes.Size = New Size(271, 23)
        txtCantPlanes.TabIndex = 3
        ' 
        ' CheckBoxIGSS
        ' 
        CheckBoxIGSS.AutoSize = True
        CheckBoxIGSS.Font = New Font("Segoe UI Variable Display Semib", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBoxIGSS.ForeColor = Color.White
        CheckBoxIGSS.Location = New Point(231, 334)
        CheckBoxIGSS.Name = "CheckBoxIGSS"
        CheckBoxIGSS.Size = New Size(54, 21)
        CheckBoxIGSS.TabIndex = 4
        CheckBoxIGSS.Text = "IGSS"
        CheckBoxIGSS.UseVisualStyleBackColor = True
        ' 
        ' CheckBoxIRTRA
        ' 
        CheckBoxIRTRA.AutoSize = True
        CheckBoxIRTRA.Font = New Font("Segoe UI Variable Display Semib", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBoxIRTRA.ForeColor = Color.White
        CheckBoxIRTRA.Location = New Point(340, 334)
        CheckBoxIRTRA.Name = "CheckBoxIRTRA"
        CheckBoxIRTRA.Size = New Size(62, 21)
        CheckBoxIRTRA.TabIndex = 5
        CheckBoxIRTRA.Text = "IRTRA"
        CheckBoxIRTRA.UseVisualStyleBackColor = True
        ' 
        ' CheckBoxISR
        ' 
        CheckBoxISR.AutoSize = True
        CheckBoxISR.Font = New Font("Segoe UI Variable Display Semib", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBoxISR.ForeColor = Color.White
        CheckBoxISR.Location = New Point(460, 334)
        CheckBoxISR.Name = "CheckBoxISR"
        CheckBoxISR.Size = New Size(46, 21)
        CheckBoxISR.TabIndex = 6
        CheckBoxISR.Text = "ISR"
        CheckBoxISR.UseVisualStyleBackColor = True
        ' 
        ' ListBoxResultados
        ' 
        ListBoxResultados.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ListBoxResultados.FormattingEnabled = True
        ListBoxResultados.ItemHeight = 17
        ListBoxResultados.Location = New Point(544, 166)
        ListBoxResultados.Name = "ListBoxResultados"
        ListBoxResultados.Size = New Size(199, 191)
        ListBoxResultados.TabIndex = 7
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Black
        Label2.Font = New Font("Segoe UI Variable Text", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.White
        Label2.Location = New Point(54, 167)
        Label2.Name = "Label2"
        Label2.Size = New Size(153, 17)
        Label2.TabIndex = 8
        Label2.Text = "Nombre del trabajador:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Black
        Label3.Font = New Font("Segoe UI Variable Text", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.White
        Label3.Location = New Point(80, 223)
        Label3.Name = "Label3"
        Label3.Size = New Size(127, 17)
        Label3.TabIndex = 9
        Label3.Text = "Seleccione un plan:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Black
        Label4.Font = New Font("Segoe UI Variable Text", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.White
        Label4.Location = New Point(95, 277)
        Label4.Name = "Label4"
        Label4.Size = New Size(112, 17)
        Label4.TabIndex = 10
        Label4.Text = "Planes vendidos:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Black
        Label5.Font = New Font("Segoe UI Variable Text", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.White
        Label5.Location = New Point(124, 335)
        Label5.Name = "Label5"
        Label5.Size = New Size(83, 17)
        Label5.TabIndex = 11
        Label5.Text = "Descuentos:"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Items.AddRange(New ToolStripItem() {CalcularToolStripMenuItem, LimpiarToolStripMenuItem, LimpiarListboxToolStripMenuItem, SalirToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(800, 25)
        MenuStrip1.TabIndex = 15
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' CalcularToolStripMenuItem
        ' 
        CalcularToolStripMenuItem.Font = New Font("Segoe UI Variable Display Semib", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CalcularToolStripMenuItem.Name = "CalcularToolStripMenuItem"
        CalcularToolStripMenuItem.Size = New Size(68, 21)
        CalcularToolStripMenuItem.Text = "Calcular"
        ' 
        ' LimpiarToolStripMenuItem
        ' 
        LimpiarToolStripMenuItem.Font = New Font("Segoe UI Variable Display Semib", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LimpiarToolStripMenuItem.Name = "LimpiarToolStripMenuItem"
        LimpiarToolStripMenuItem.Size = New Size(118, 21)
        LimpiarToolStripMenuItem.Text = "Limpiar entradas"
        ' 
        ' LimpiarListboxToolStripMenuItem
        ' 
        LimpiarListboxToolStripMenuItem.Font = New Font("Segoe UI Variable Display Semib", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LimpiarListboxToolStripMenuItem.Name = "LimpiarListboxToolStripMenuItem"
        LimpiarListboxToolStripMenuItem.Size = New Size(105, 21)
        LimpiarListboxToolStripMenuItem.Text = "Limpiar listbox"
        ' 
        ' SalirToolStripMenuItem
        ' 
        SalirToolStripMenuItem.Font = New Font("Segoe UI Variable Display Semib", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SalirToolStripMenuItem.Name = "SalirToolStripMenuItem"
        SalirToolStripMenuItem.Size = New Size(45, 21)
        SalirToolStripMenuItem.Text = "Salir"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Black
        ClientSize = New Size(800, 450)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(ListBoxResultados)
        Controls.Add(CheckBoxISR)
        Controls.Add(CheckBoxIRTRA)
        Controls.Add(CheckBoxIGSS)
        Controls.Add(txtCantPlanes)
        Controls.Add(ComboBoxPlanes)
        Controls.Add(txtTrabajador)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        ForeColor = Color.Black
        Name = "Form1"
        Text = "Form1"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtTrabajador As TextBox
    Friend WithEvents ComboBoxPlanes As ComboBox
    Friend WithEvents txtCantPlanes As TextBox
    Friend WithEvents CheckBoxIGSS As CheckBox
    Friend WithEvents CheckBoxIRTRA As CheckBox
    Friend WithEvents CheckBoxISR As CheckBox
    Friend WithEvents ListBoxResultados As ListBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents CalcularToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LimpiarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LimpiarListboxToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalirToolStripMenuItem As ToolStripMenuItem

    Private Sub LimpiarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LimpiarToolStripMenuItem.Click
        txtTrabajador.Clear()
        txtCantPlanes.Clear()
        ComboBoxPlanes.SelectedIndex = -1
        CheckBoxIGSS.Checked = False
        CheckBoxIRTRA.Checked = False
        CheckBoxISR.Checked = False
    End Sub

    Private Sub CalcularToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CalcularToolStripMenuItem.Click
        If txtTrabajador.Text = "" Then
            MessageBox.Show("Ingresar el nombre del trabajador")
            Exit Sub
        End If

        Dim cantidad As Integer
        If Not Integer.TryParse(txtCantPlanes.Text, cantidad) OrElse cantidad <= 0 Then
            MessageBox.Show("Ingrese una cantidad valida de planes")
            Exit Sub
        End If

        If ComboBoxPlanes.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione un plan funerario")
            Exit Sub
        End If

        If Not (CheckBoxIGSS.Checked Or CheckBoxISR.Checked Or CheckBoxIRTRA.Checked) Then
            MessageBox.Show("Seleccione un descuento")
            Exit Sub
        End If

        Dim precio As Double
        Dim bono As Double

        Select Case ComboBoxPlanes.SelectedIndex
            Case 0
                precio = 35000
                bono = 0.075
            Case 1
                precio = 28000
                bono = 0.055
            Case 2
                precio = 23000
                bono = 0.035
        End Select

        Dim parcial As Double = Math.Round(cantidad * precio * bono, 2)
        Dim descuentoIGSS As Double = 0
        Dim descuentoIRTRA As Double = 0
        Dim descuentoISR As Double = 0

        If CheckBoxIGSS.Checked Then descuentoIGSS = Math.Round(parcial * 0.0482, 2)
        If CheckBoxIRTRA.Checked Then descuentoIRTRA = Math.Round(parcial * 0.048, 2)
        If CheckBoxISR.Checked Then descuentoISR = Math.Round(parcial * 0.07, 2)

        Dim totalDescuentos As Double = descuentoIGSS + descuentoIRTRA + descuentoISR

        Dim sueldoFinal As Double = Math.Round(parcial - totalDescuentos, 2)

        ListBoxResultados.Items.Clear()
        ListBoxResultados.Items.Add("Trabajador: " & txtTrabajador.Text)
        ListBoxResultados.Items.Add("Plan: " & ComboBoxPlanes.Text)
        ListBoxResultados.Items.Add("Cantidad vendida: " & cantidad)
        ListBoxResultados.Items.Add("Sueldo Parcial: Q" & parcial)
        ListBoxResultados.Items.Add("IGSS: Q" & descuentoIGSS)
        ListBoxResultados.Items.Add("IRTRA: Q" & descuentoIRTRA)
        ListBoxResultados.Items.Add("ISR: Q" & descuentoISR)
        ListBoxResultados.Items.Add("Total Descuentos: Q" & totalDescuentos)
        ListBoxResultados.Items.Add("Sueldo Final: Q" & sueldoFinal)
    End Sub

    Private Sub LimpiarListboxToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LimpiarListboxToolStripMenuItem.Click
        ListBoxResultados.Items.Clear()
    End Sub

    Private Sub SalirToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalirToolStripMenuItem.Click
        Dim respuesta As DialogResult
        respuesta = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If respuesta = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub
End Class
