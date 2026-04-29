using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoWinForms
{
    public partial class FormEscolha : Form
    {
        public FormEscolha()
        {
            InitializeComponent();
        }

        private void btn_Bebidas_A_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormBebidas fPrincipal = new FormBebidas();
            fPrincipal.ShowDialog();
            this.Show();
        }

        private void btn_Acompanhamentos_A_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormAcompanhamentos fPrincipal = new FormAcompanhamentos();
            fPrincipal.ShowDialog();
            this.Show();
        }

        private void btn_Lanche_A_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormLanche fPrincipal = new FormLanche();
            fPrincipal.ShowDialog();
            this.Show();
        }

        private void btn_Combos_A_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormCombos fPrincipal = new FormCombos();
            fPrincipal.ShowDialog();
            this.Show();
        }
    }
}
