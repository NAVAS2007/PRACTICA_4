namespace Guia7_20253469
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            textcode2 = new TextBox();
            textnom2 = new TextBox();
            textapel2 = new TextBox();
            textedad2 = new TextBox();
            insertar2 = new Button();
            buscar2 = new Button();
            groupBox1 = new GroupBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            txtCodigo = new TextBox();
            txtNombre1 = new TextBox();
            txtNombre2 = new TextBox();
            txtApellido1 = new TextBox();
            txtApellido2 = new TextBox();
            txtEdad3 = new TextBox();
            txtDireccion = new TextBox();
            btnBuscar3 = new Button();
            btnInsertar3 = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            groupBox2 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(44, 193);
            label4.Name = "label4";
            label4.Size = new Size(51, 20);
            label4.TabIndex = 7;
            label4.Text = "Edad: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(44, 146);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 6;
            label3.Text = "Apellido:  ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(44, 98);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 5;
            label2.Text = "Nombre: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(44, 52);
            label1.Name = "label1";
            label1.Size = new Size(66, 20);
            label1.TabIndex = 4;
            label1.Text = "Codigo: ";
            // 
            // textcode2
            // 
            textcode2.BackColor = SystemColors.InactiveCaption;
            textcode2.Location = new Point(148, 43);
            textcode2.Multiline = true;
            textcode2.Name = "textcode2";
            textcode2.Size = new Size(201, 29);
            textcode2.TabIndex = 8;
            // 
            // textnom2
            // 
            textnom2.BackColor = SystemColors.InactiveCaption;
            textnom2.Location = new Point(148, 89);
            textnom2.Multiline = true;
            textnom2.Name = "textnom2";
            textnom2.Size = new Size(201, 29);
            textnom2.TabIndex = 9;
            // 
            // textapel2
            // 
            textapel2.BackColor = SystemColors.InactiveCaption;
            textapel2.Location = new Point(148, 137);
            textapel2.Multiline = true;
            textapel2.Name = "textapel2";
            textapel2.Size = new Size(201, 29);
            textapel2.TabIndex = 10;
            // 
            // textedad2
            // 
            textedad2.BackColor = SystemColors.InactiveCaption;
            textedad2.Location = new Point(148, 184);
            textedad2.Multiline = true;
            textedad2.Name = "textedad2";
            textedad2.Size = new Size(201, 29);
            textedad2.TabIndex = 11;
            // 
            // insertar2
            // 
            insertar2.BackColor = Color.Firebrick;
            insertar2.FlatStyle = FlatStyle.Popup;
            insertar2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            insertar2.ForeColor = SystemColors.ButtonFace;
            insertar2.Location = new Point(425, 176);
            insertar2.Name = "insertar2";
            insertar2.Size = new Size(116, 35);
            insertar2.TabIndex = 13;
            insertar2.Text = "INSERTAR";
            insertar2.UseVisualStyleBackColor = false;
            insertar2.Click += insertar2_Click;
            // 
            // buscar2
            // 
            buscar2.BackColor = Color.MediumSeaGreen;
            buscar2.FlatStyle = FlatStyle.Popup;
            buscar2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buscar2.ForeColor = SystemColors.ButtonFace;
            buscar2.Location = new Point(425, 43);
            buscar2.Name = "buscar2";
            buscar2.Size = new Size(116, 35);
            buscar2.TabIndex = 12;
            buscar2.Text = "BUSCAR ";
            buscar2.UseVisualStyleBackColor = false;
            buscar2.Click += buscar2_Click;
            // 
            // groupBox1
            // 
            groupBox1.AccessibleRole = AccessibleRole.TitleBar;
            groupBox1.BackColor = SystemColors.Control;
            groupBox1.Controls.Add(insertar2);
            groupBox1.Controls.Add(buscar2);
            groupBox1.Controls.Add(textedad2);
            groupBox1.Controls.Add(textapel2);
            groupBox1.Controls.Add(textnom2);
            groupBox1.Controls.Add(textcode2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = SystemColors.ControlText;
            groupBox1.Location = new Point(161, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(579, 259);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "INSERCCIÓN DE DATOS ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(24, 42);
            label5.Name = "label5";
            label5.Size = new Size(66, 20);
            label5.TabIndex = 15;
            label5.Text = "Código: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(223, 42);
            label6.Name = "label6";
            label6.Size = new Size(124, 20);
            label6.TabIndex = 16;
            label6.Text = "Primer Nombre: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(578, 42);
            label7.Name = "label7";
            label7.Size = new Size(139, 20);
            label7.TabIndex = 17;
            label7.Text = "Segundo Nombre: ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(223, 120);
            label8.Name = "label8";
            label8.Size = new Size(124, 20);
            label8.TabIndex = 18;
            label8.Text = "Primer Apellido: ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(578, 120);
            label9.Name = "label9";
            label9.Size = new Size(135, 20);
            label9.TabIndex = 19;
            label9.Text = "Segundo Apellido:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(24, 120);
            label10.Name = "label10";
            label10.Size = new Size(51, 20);
            label10.TabIndex = 14;
            label10.Text = "Edad: ";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(6, 182);
            label11.Name = "label11";
            label11.Size = new Size(78, 20);
            label11.TabIndex = 20;
            label11.Text = "Dirección:";
            // 
            // txtCodigo
            // 
            txtCodigo.BackColor = SystemColors.InactiveCaption;
            txtCodigo.Location = new Point(96, 33);
            txtCodigo.Multiline = true;
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 29);
            txtCodigo.TabIndex = 14;
            // 
            // txtNombre1
            // 
            txtNombre1.BackColor = SystemColors.InactiveCaption;
            txtNombre1.Location = new Point(353, 33);
            txtNombre1.Multiline = true;
            txtNombre1.Name = "txtNombre1";
            txtNombre1.Size = new Size(201, 29);
            txtNombre1.TabIndex = 14;
            // 
            // txtNombre2
            // 
            txtNombre2.BackColor = SystemColors.InactiveCaption;
            txtNombre2.Location = new Point(714, 33);
            txtNombre2.Multiline = true;
            txtNombre2.Name = "txtNombre2";
            txtNombre2.Size = new Size(201, 29);
            txtNombre2.TabIndex = 21;
            // 
            // txtApellido1
            // 
            txtApellido1.BackColor = SystemColors.InactiveCaption;
            txtApellido1.Location = new Point(353, 111);
            txtApellido1.Multiline = true;
            txtApellido1.Name = "txtApellido1";
            txtApellido1.Size = new Size(201, 29);
            txtApellido1.TabIndex = 22;
            // 
            // txtApellido2
            // 
            txtApellido2.BackColor = SystemColors.InactiveCaption;
            txtApellido2.Location = new Point(714, 111);
            txtApellido2.Multiline = true;
            txtApellido2.Name = "txtApellido2";
            txtApellido2.Size = new Size(201, 29);
            txtApellido2.TabIndex = 23;
            // 
            // txtEdad3
            // 
            txtEdad3.BackColor = SystemColors.InactiveCaption;
            txtEdad3.Location = new Point(96, 111);
            txtEdad3.Multiline = true;
            txtEdad3.Name = "txtEdad3";
            txtEdad3.Size = new Size(100, 29);
            txtEdad3.TabIndex = 14;
            // 
            // txtDireccion
            // 
            txtDireccion.BackColor = SystemColors.InactiveCaption;
            txtDireccion.Location = new Point(96, 173);
            txtDireccion.Multiline = true;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(819, 29);
            txtDireccion.TabIndex = 24;
            // 
            // btnBuscar3
            // 
            btnBuscar3.BackColor = Color.LimeGreen;
            btnBuscar3.FlatStyle = FlatStyle.Popup;
            btnBuscar3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar3.ForeColor = SystemColors.ButtonFace;
            btnBuscar3.Location = new Point(108, 249);
            btnBuscar3.Name = "btnBuscar3";
            btnBuscar3.Size = new Size(116, 35);
            btnBuscar3.TabIndex = 14;
            btnBuscar3.Text = "BUSCAR ";
            btnBuscar3.UseVisualStyleBackColor = false;
            btnBuscar3.Click += btnBuscar3_Click;
            // 
            // btnInsertar3
            // 
            btnInsertar3.BackColor = Color.DarkOrange;
            btnInsertar3.FlatStyle = FlatStyle.Popup;
            btnInsertar3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsertar3.ForeColor = SystemColors.ButtonFace;
            btnInsertar3.Location = new Point(271, 249);
            btnInsertar3.Name = "btnInsertar3";
            btnInsertar3.Size = new Size(116, 35);
            btnInsertar3.TabIndex = 25;
            btnInsertar3.Text = "INSERTAR";
            btnInsertar3.UseVisualStyleBackColor = false;
            btnInsertar3.Click += btnInsertar3_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.LightSeaGreen;
            btnActualizar.FlatStyle = FlatStyle.Popup;
            btnActualizar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.ForeColor = SystemColors.ButtonFace;
            btnActualizar.Location = new Point(438, 249);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(116, 35);
            btnActualizar.TabIndex = 26;
            btnActualizar.Text = "ACTUALIZAR";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Brown;
            btnEliminar.FlatStyle = FlatStyle.Popup;
            btnEliminar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = SystemColors.ButtonFace;
            btnEliminar.Location = new Point(610, 249);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(116, 35);
            btnEliminar.TabIndex = 27;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnEliminar);
            groupBox2.Controls.Add(btnActualizar);
            groupBox2.Controls.Add(btnInsertar3);
            groupBox2.Controls.Add(btnBuscar3);
            groupBox2.Controls.Add(txtDireccion);
            groupBox2.Controls.Add(txtEdad3);
            groupBox2.Controls.Add(txtApellido2);
            groupBox2.Controls.Add(txtApellido1);
            groupBox2.Controls.Add(txtNombre2);
            groupBox2.Controls.Add(txtNombre1);
            groupBox2.Controls.Add(txtCodigo);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(23, 355);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(936, 316);
            groupBox2.TabIndex = 28;
            groupBox2.TabStop = false;
            groupBox2.Text = "MANTENIMIENTO DE REGISTROS";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(991, 707);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form2";
            Text = "Form2";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textcode2;
        private TextBox textnom2;
        private TextBox textapel2;
        private TextBox textedad2;
        private Button insertar2;
        private Button buscar2;
        private GroupBox groupBox1;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox txtCodigo;
        private TextBox txtNombre1;
        private TextBox txtNombre2;
        private TextBox txtApellido1;
        private TextBox txtApellido2;
        private TextBox txtEdad3;
        private TextBox txtDireccion;
        private Button btnBuscar3;
        private Button btnInsertar3;
        private Button btnActualizar;
        private Button btnEliminar;
        private GroupBox groupBox2;
    }
}