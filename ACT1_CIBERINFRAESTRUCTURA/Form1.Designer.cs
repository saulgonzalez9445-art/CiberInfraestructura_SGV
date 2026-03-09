namespace ACT1_CIBERINFRAESTRUCTURA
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
            txtPassword1 = new TextBox();
            txtPassword2 = new TextBox();
            btnValidar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtPassword1
            // 
            txtPassword1.Location = new Point(231, 135);
            txtPassword1.Name = "txtPassword1";
            txtPassword1.Size = new Size(235, 23);
            txtPassword1.TabIndex = 0;
            // 
            // txtPassword2
            // 
            txtPassword2.Location = new Point(231, 187);
            txtPassword2.Name = "txtPassword2";
            txtPassword2.Size = new Size(235, 23);
            txtPassword2.TabIndex = 1;
            // 
            // btnValidar
            // 
            btnValidar.BackColor = Color.Green;
            btnValidar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnValidar.ForeColor = Color.GreenYellow;
            btnValidar.Location = new Point(372, 230);
            btnValidar.Name = "btnValidar";
            btnValidar.Size = new Size(118, 28);
            btnValidar.TabIndex = 2;
            btnValidar.Text = "VALIDAR";
            btnValidar.UseVisualStyleBackColor = false;
            btnValidar.Click += btnValidar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(44, 137);
            label1.Name = "label1";
            label1.Size = new Size(100, 21);
            label1.TabIndex = 3;
            label1.Text = "Contraseña:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(44, 189);
            label2.Name = "label2";
            label2.Size = new Size(181, 21);
            label2.TabIndex = 4;
            label2.Text = "Confirmar Contraseña:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(157, 51);
            label3.Name = "label3";
            label3.Size = new Size(234, 30);
            label3.TabIndex = 5;
            label3.Text = "CREAR CONTRASEÑA";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(530, 283);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnValidar);
            Controls.Add(txtPassword2);
            Controls.Add(txtPassword1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPassword1;
        private TextBox txtPassword2;
        private Button btnValidar;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
