using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MJERP
{
    public partial class LoginTextBoxUC : UserControl
    {
        public LoginTextBoxUC()
        {
            InitializeComponent();
        }

        public string _Lable = "default Value";
        public bool _IsPassword = false;
        public string Lable
        {
            get { return _Lable; }
            set { _Lable = value; }
        }

        public bool isPassword
        {
            get { return _IsPassword; }
            set { _IsPassword = value; }
        }


        public string txtContain
        {
            get { return textBox1.Text; }
        }



        private void LoginTextBoxUC_Paint(object sender, PaintEventArgs e)
        {
            label1.Text = Lable;

            if(isPassword)
            {
                textBox1.UseSystemPasswordChar = true;  
            }else
            {
                textBox1.UseSystemPasswordChar = false;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

}
