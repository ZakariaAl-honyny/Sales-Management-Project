using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalesManagement
{
    public partial class frmMain : Form
    {
        private frmLogin _frmLogin;

        public frmMain(frmLogin frmLogin)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            this.Top = 0;

            var MdiContainerPage = this.Controls.OfType<MdiClient>().FirstOrDefault();
            if (MdiContainerPage != null)
                MdiContainerPage.BackColor = Color.DarkGoldenrod;
            //MdiContainerPage.BackColor = Color.LightGray;
            //MdiContainerPage.BackColor = Color.WhiteSmoke;

        }

        private void msbtnLogout_Click(object sender, EventArgs e)
        {
            _frmLogin.Show();
            this.Close();
        }

        private void _OpenForm(Form form)
        {
            foreach (Form frm in Application.OpenForms)
            {
                if (frm.Name == "frmLogin" || frm.Name == "frmMain") continue;
                if (frm.Name == form.Name)
                {
                    frm.Activate(); // Focus
                    //frm.BringToFront();
                    frm.WindowState = FormWindowState.Normal;
                    return;
                }
            }

            form.Icon = this.Icon;
            form.MdiParent = this;
            form.Show();
            //form.ShowDialog();
        }

        private void msbtnAddCategory_Click(object sender, EventArgs e)
        {
            _OpenForm(new frmAddUpdateCategory());
            //frmAddUpdateCategory frm = new frmAddUpdateCategory();
            //frm.MdiParent = this;
            //frm.Show();
        }
    }
}
