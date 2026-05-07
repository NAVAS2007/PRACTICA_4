namespace Guia7_20253469
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textcode1 = new TextBox();
            textnom1 = new TextBox();
            textapel1 = new TextBox();
            textedad1 = new TextBox();
            buscar1 = new Button();
            modidficar1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(91, 62);
            label1.Name = "label1";
            label1.Size = new Size(66, 20);
            label1.TabIndex = 0;
            label1.Text = "Codigo: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(91, 108);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 1;
            label2.Text = "Nombre: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(91, 156);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 2;
            label3.Text = "Apellido:  ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(91, 203);
            label4.Name = "label4";
            label4.Size = new Size(51, 20);
            label4.TabIndex = 3;
            label4.Text = "Edad: ";
            // 
            // textcode1
            // 
            textcode1.BackColor = SystemColors.InactiveCaption;
            textcode1.Location = new Point(178, 53);
            textcode1.Multiline = true;
            textcode1.Name = "textcode1";
            textcode1.Size = new Size(201, 29);
            textcode1.TabIndex = 4;
            // 
            // textnom1
            // 
            textnom1.BackColor = SystemColors.InactiveCaption;
            textnom1.Location = new Point(178, 99);
            textnom1.Multiline = true;
            textnom1.Name = "textnom1";
            textnom1.Size = new Size(201, 29);
            textnom1.TabIndex = 5;
            textnom1.Visible = false;
            // 
            // textapel1
            // 
            textapel1.BackColor = SystemColors.InactiveCaption;
            textapel1.Location = new Point(178, 147);
            textapel1.Multiline = true;
            textapel1.Name = "textapel1";
            textapel1.Size = new Size(201, 29);
            textapel1.TabIndex = 6;
            textapel1.Visible = false;
            // 
            // textedad1
            // 
            textedad1.BackColor = SystemColors.InactiveCaption;
            textedad1.Location = new Point(178, 194);
            textedad1.Multiline = true;
            textedad1.Name = "textedad1";
            textedad1.Size = new Size(201, 29);
            textedad1.TabIndex = 7;
            textedad1.Visible = false;
            // 
            // buscar1
            // 
            buscar1.BackColor = Color.MediumSeaGreen;
            buscar1.FlatStyle = FlatStyle.Popup;
            buscar1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buscar1.ForeColor = SystemColors.ButtonFace;
            buscar1.Location = new Point(444, 93);
            buscar1.Name = "buscar1";
            buscar1.Size = new Size(116, 35);
            buscar1.TabIndex = 8;
            buscar1.Text = "BUSCAR ";
            buscar1.UseVisualStyleBackColor = false;
            buscar1.Click += buscar1_Click;
            // 
            // modidficar1
            // 
            modidficar1.BackColor = Color.Orange;
            modidficar1.FlatStyle = FlatStyle.Popup;
            modidficar1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            modidficar1.ForeColor = SystemColors.ButtonFace;
            modidficar1.Location = new Point(444, 156);
            modidficar1.Name = "modidficar1";
            modidficar1.Size = new Size(116, 35);
            modidficar1.TabIndex = 9;
            modidficar1.Text = "MODIFICAR ";
            modidficar1.UseVisualStyleBackColor = false;
            modidficar1.Visible = false;
            modidficar1.Click += modidficar1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(666, 286);
            Controls.Add(modidficar1);
            Controls.Add(buscar1);
            Controls.Add(textedad1);
            Controls.Add(textapel1);
            Controls.Add(textnom1);
            Controls.Add(textcode1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textcode1;
        private TextBox textnom1;
        private TextBox textapel1;
        private TextBox textedad1;
        private Button buscar1;
        private Button modidficar1;
    }
}
