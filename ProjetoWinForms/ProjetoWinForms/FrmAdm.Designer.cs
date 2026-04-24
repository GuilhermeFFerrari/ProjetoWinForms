namespace ProjetoWinForms
{
    partial class FrmAdm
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
            this.btnEntrarAdm = new System.Windows.Forms.Button();
            this.txtSenhaAdm = new System.Windows.Forms.TextBox();
            this.txtUsuarioAdm = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnEntrarAdm
            // 
            this.btnEntrarAdm.BackColor = System.Drawing.Color.Maroon;
            this.btnEntrarAdm.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkRed;
            this.btnEntrarAdm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Brown;
            this.btnEntrarAdm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEntrarAdm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntrarAdm.Location = new System.Drawing.Point(176, 160);
            this.btnEntrarAdm.Name = "btnEntrarAdm";
            this.btnEntrarAdm.Size = new System.Drawing.Size(123, 41);
            this.btnEntrarAdm.TabIndex = 1;
            this.btnEntrarAdm.Text = "Entrar";
            this.btnEntrarAdm.UseVisualStyleBackColor = false;
            this.btnEntrarAdm.Click += new System.EventHandler(this.btnEntrarAdm_Click);
            // 
            // txtSenhaAdm
            // 
            this.txtSenhaAdm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSenhaAdm.ForeColor = System.Drawing.Color.Silver;
            this.txtSenhaAdm.Location = new System.Drawing.Point(142, 118);
            this.txtSenhaAdm.Name = "txtSenhaAdm";
            this.txtSenhaAdm.Size = new System.Drawing.Size(205, 24);
            this.txtSenhaAdm.TabIndex = 2;
            this.txtSenhaAdm.Text = "senha";
            this.txtSenhaAdm.Enter += new System.EventHandler(this.txtSenhaAdm_Enter);
            this.txtSenhaAdm.Leave += new System.EventHandler(this.txtSenhaAdm_Leave);
            // 
            // txtUsuarioAdm
            // 
            this.txtUsuarioAdm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsuarioAdm.ForeColor = System.Drawing.Color.Silver;
            this.txtUsuarioAdm.Location = new System.Drawing.Point(142, 60);
            this.txtUsuarioAdm.Name = "txtUsuarioAdm";
            this.txtUsuarioAdm.Size = new System.Drawing.Size(205, 24);
            this.txtUsuarioAdm.TabIndex = 2;
            this.txtUsuarioAdm.Text = "usuario";
            this.txtUsuarioAdm.Enter += new System.EventHandler(this.txtUsuarioAdm_Enter);
            this.txtUsuarioAdm.Leave += new System.EventHandler(this.txtUsuarioAdm_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(55, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "usuario";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(63, 118);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "senha";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(199, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "login adm";
            // 
            // FrmAdm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkRed;
            this.ClientSize = new System.Drawing.Size(470, 213);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtUsuarioAdm);
            this.Controls.Add(this.txtSenhaAdm);
            this.Controls.Add(this.btnEntrarAdm);
            this.Name = "FrmAdm";
            this.Text = "FrmAdm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEntrarAdm;
        private System.Windows.Forms.TextBox txtSenhaAdm;
        private System.Windows.Forms.TextBox txtUsuarioAdm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}