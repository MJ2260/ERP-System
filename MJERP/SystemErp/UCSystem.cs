using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MJERP.SystemErp
{
    public partial class UCSystem : UserControl
    {
        private MainForm mainForm;
        public UCSystem(MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddOpeningBalance frm  = new frmAddOpeningBalance();
            frm.ShowDialog();
        }
    }
}
