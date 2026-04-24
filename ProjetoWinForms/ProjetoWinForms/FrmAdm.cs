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
    public partial class FrmAdm : Form
    {
        public FrmAdm()
        {
            InitializeComponent();
        }

        private void txtSenhaAdm_Enter(object sender, EventArgs e)
        {
            if(txtSenhaAdm.Text == "senha")
            {
                txtSenhaAdm.Clear();
            }
            txtSenhaAdm.BackColor = Color.Yellow;
            txtSenhaAdm.Font = new Font(txtSenhaAdm.Font, FontStyle.Bold);
            txtSenhaAdm.UseSystemPasswordChar = true;
        }

        private void txtSenhaAdm_Leave(object sender, EventArgs e)
        {
            if( txtSenhaAdm.Text.Trim() =="")
            {
                txtSenhaAdm.UseSystemPasswordChar = false;
                txtSenhaAdm.Font = new Font(txtSenhaAdm.Font, FontStyle.Regular);
                txtSenhaAdm.Text = "senha";
            }
            txtSenhaAdm.BackColor = Color.White;
        }

        private void txtUsuarioAdm_Enter(object sender, EventArgs e)
        {
            if( txtUsuarioAdm.Text == "usuario" )
            {
                txtUsuarioAdm.Clear();
                txtUsuarioAdm.Font = new Font(txtUsuarioAdm.Font, FontStyle.Bold);
            }
            txtUsuarioAdm.BackColor = Color.Yellow;
        }

        private void txtUsuarioAdm_Leave(object sender, EventArgs e)
        {
            if(txtUsuarioAdm.Text.Trim() == "")
            {
                txtUsuarioAdm.Text = "usuario";
                txtUsuarioAdm.Font = new Font(txtUsuarioAdm.Font, FontStyle.Regular);
            }
            txtUsuarioAdm.BackColor = Color.White;
        }

        private void btnEntrarAdm_Click(object sender, EventArgs e)
        {
            if(txtUsuarioAdm.Text == "Bruno" && txtSenhaAdm.Text == "Vasco")
            {
                this.Hide();

            }
        }
    }
}
