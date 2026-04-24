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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnEntrarCliente_Click(object sender, EventArgs e)
        {

        }

        private void btnEntrarAdm_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmAdm frmAdm = new FrmAdm();
            frmAdm.ShowDialog();
        }
    }
}
