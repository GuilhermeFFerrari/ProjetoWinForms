namespace ProjetoWinForms
{
    partial class FormLogin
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
            this.btnEntrarCliente = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnEntrarAdm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnEntrarCliente
            // 
            this.btnEntrarCliente.BackColor = System.Drawing.Color.Maroon;
            this.btnEntrarCliente.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkRed;
            this.btnEntrarCliente.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Brown;
            this.btnEntrarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEntrarCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntrarCliente.Location = new System.Drawing.Point(69, 126);
            this.btnEntrarCliente.Name = "btnEntrarCliente";
            this.btnEntrarCliente.Size = new System.Drawing.Size(122, 47);
            this.btnEntrarCliente.TabIndex = 0;
            this.btnEntrarCliente.Text = "Entrar";
            this.btnEntrarCliente.UseVisualStyleBackColor = false;
            this.btnEntrarCliente.Click += new System.EventHandler(this.btnEntrarCliente_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(278, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "Administrador";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(89, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "Cliente";
            // 
            // btnEntrarAdm
            // 
            this.btnEntrarAdm.BackColor = System.Drawing.Color.Maroon;
            this.btnEntrarAdm.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkRed;
            this.btnEntrarAdm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Brown;
            this.btnEntrarAdm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEntrarAdm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntrarAdm.Location = new System.Drawing.Point(282, 126);
            this.btnEntrarAdm.Name = "btnEntrarAdm";
            this.btnEntrarAdm.Size = new System.Drawing.Size(122, 47);
            this.btnEntrarAdm.TabIndex = 0;
            this.btnEntrarAdm.Text = "Entrar";
            this.btnEntrarAdm.UseVisualStyleBackColor = false;
            this.btnEntrarAdm.Click += new System.EventHandler(this.btnEntrarAdm_Click);
            // 
            // FormLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkRed;
            this.ClientSize = new System.Drawing.Size(489, 224);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnEntrarAdm);
            this.Controls.Add(this.btnEntrarCliente);
            this.Name = "FormLogin";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnEntrarCliente;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnEntrarAdm;
    }
}

