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
    public partial class UCBackground : UserControl
    {
        public UCBackground()
        {
            InitializeComponent();
        }

        private void UCBackground_Load(object sender, EventArgs e)
        {
            PictureBox pic = new PictureBox();

            pic.Location = new Point(539, 265);
            pic.Size = new Size(290, 100);

            pic.Image = MJERP.Properties.Resources.MJ_Word1;

            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = Color.Transparent;
            pic.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            this.Controls.Add(pic);
        }
    }
}
