using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MJERPBusinessLayer.Core;
using static MJERPBusinessLayer.Security;

namespace MJERP
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UsersService usersService = new UsersService();
           var result = usersService.Login(loginTextBoxUCUserName.txtContain,loginTextBoxUCPassword.txtContain);

            if(result.Success)
            {
                Session.Start(result.Data);
                MainForm mainForm = new MainForm(this);
                this.Hide();
                mainForm.ShowDialog();

            }else
                MessageBox.Show(result.Message);
        }

        private void label1_Click(object sender, EventArgs e)
        {
             
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
