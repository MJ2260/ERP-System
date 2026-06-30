using System;
using System.Drawing;
using System.Windows.Forms;
using MJERP.AI;
using MJERP.Customers;
using MJERP.DashBord;
using MJERP.Fininacial;
using MJERP.Products_Variants;
using MJERP.Purchases;
using MJERP.Reports;
using MJERP.Sales;
using MJERP.Suppliers;
using MJERP.SystemErp;
using MJERP.Warehouses;
using MJERPBusinessLayer.AI.Helpers;
using MJERPBusinessLayer.AI.Models;
using MJERPBusinessLayer.AI.Routing;
using MJERPBusinessLayer.AI.Services;

namespace MJERP
{
    public partial class MainForm : Form
    {
        System.Windows.Forms.Button activeButton = null;

        Color normalColor = Color.FromArgb(35, 45, 59);
        Color hoverColor = Color.FromArgb(55, 65, 80);
        //Color activeColor = Color.FromArgb(111, 66, 193);
        Color activeColor = Color.FromArgb(9, 74, 158);

        bool SideBarExpand = true;

        private frmLogin _frLogin;
        public MainForm(frmLogin frmLogin)
        {
            InitializeComponent();
            _frLogin = frmLogin;
        }
        public MainForm()
        {
            InitializeComponent();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            SetupMenuButtons(SideBarPanel);
            DateTimeTimer.Start();

            btnmain_Click(sender, e);

        }

        private void HandlMax()
        {
            pictureBox1.Dock = DockStyle.Right;
            btnmain.ImageAlign = ContentAlignment.MiddleRight;
            btnsales.ImageAlign = ContentAlignment.MiddleRight; ;
            btnproduct.ImageAlign = ContentAlignment.MiddleRight;
            btnfinan.ImageAlign = ContentAlignment.MiddleRight;
            btnwarehouses.ImageAlign = ContentAlignment.MiddleRight;
            btnsystem.ImageAlign = ContentAlignment.MiddleRight;
            btnsup.ImageAlign = ContentAlignment.MiddleRight;
            btncustomer.ImageAlign = ContentAlignment.MiddleRight;
            btnAI.ImageAlign = ContentAlignment.MiddleRight;
            btnIntalment.ImageAlign = ContentAlignment.MiddleRight;
            btnpurchase.ImageAlign = ContentAlignment.MiddleRight;
            btnReport.ImageAlign = ContentAlignment.MiddleRight;


            btnmain.Text = btnmain.Tag.ToString();
            btnsales.Text = btnsales.Tag.ToString();
            btnproduct.Text = btnproduct.Tag.ToString();
            btnfinan.Text = btnfinan.Tag.ToString();
            btnwarehouses.Text = btnwarehouses.Tag.ToString();
            btnsystem.Text = btnsystem.Tag.ToString();
            btnsup.Text = btnsup.Tag.ToString();
            btncustomer.Text = btncustomer.Tag.ToString();
            btnAI.Text = btnAI.Tag.ToString();
            btnIntalment.Text = btnIntalment.Tag.ToString();
            btnpurchase.Text = btnpurchase.Tag.ToString();
            btnReport.Text = btnReport.Tag.ToString();
            lbname.Text = "MJ ERP";

        }
        private void HandlMini()
        {
            pictureBox1.Dock = DockStyle.Left;
            btnmain.ImageAlign = ContentAlignment.MiddleLeft;
            btnsales.ImageAlign = ContentAlignment.MiddleLeft; ;
            btnproduct.ImageAlign = ContentAlignment.MiddleLeft;
            btnfinan.ImageAlign = ContentAlignment.MiddleLeft;
            btnwarehouses.ImageAlign = ContentAlignment.MiddleLeft;
            btnsystem.ImageAlign = ContentAlignment.MiddleLeft;
            btnsup.ImageAlign = ContentAlignment.MiddleLeft;
            btncustomer.ImageAlign = ContentAlignment.MiddleLeft;
            btnAI.ImageAlign = ContentAlignment.MiddleLeft;
            btnIntalment.ImageAlign = ContentAlignment.MiddleLeft;
            btnpurchase.ImageAlign = ContentAlignment.MiddleLeft;
            btnReport.ImageAlign = ContentAlignment.MiddleLeft;


            btnmain.Text = "";
            btnsales.Text = "";
            btnproduct.Text = "";
            btnfinan.Text = "";
            btnwarehouses.Text = "";
            btnsystem.Text = "";
            btnsup.Text = "";
            btncustomer.Text = "";
            btnAI.Text = "";
            btnIntalment.Text = "";
            btnpurchase.Text = "";
            btnReport.Text = "";
            lbname.Text = "";


        }

        private void sideBarTimer_Tick_1(object sender, EventArgs e)
        {
            if (SideBarExpand)
            {
                SideBarPanel.Width -= 30;

                if (SideBarPanel.Width <= 50)
                {
                    HandlMini();
                    SideBarExpand = false;
                    sideBarTimer.Stop();


                }
            }
            else
            {
                SideBarPanel.Width += 30;

                if (SideBarPanel.Width >= 198)
                {
                    HandlMax();
                    SideBarExpand = true;
                    sideBarTimer.Stop();


                }
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            sideBarTimer.Start();
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button btn = (System.Windows.Forms.Button)sender;

            // رجع القديم
            if (activeButton != null)
                activeButton.BackColor = normalColor;

            // حدد الجديد
            activeButton = btn;
            btn.BackColor = activeColor;
        }

        private void MenuButton_MouseEnter(object sender, EventArgs e)
        {
            System.Windows.Forms.Button btn = (System.Windows.Forms.Button)sender;

            if (btn != activeButton)
                btn.BackColor = hoverColor;
        }
        private void MenuButton_MouseLeave(object sender, EventArgs e)
        {
            System.Windows.Forms.Button btn = (System.Windows.Forms.Button)sender;

            if (btn != activeButton)
                btn.BackColor = normalColor;
        }

        private void SetupMenuButtons(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is System.Windows.Forms.Button btn)
                {
                    btn.Click += MenuButton_Click;
                    btn.MouseEnter += MenuButton_MouseEnter;
                    btn.MouseLeave += MenuButton_MouseLeave;
                }

                if (ctrl.HasChildren)
                    SetupMenuButtons(ctrl);
            }
        }


        private void btnmain_Click(object sender, EventArgs e)
        {
            UCDashboard uc = new UCDashboard(); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            MainPanel.Controls.Clear(); // تنظيف

            MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void btnsales_Click(object sender, EventArgs e)
        {
            USPOS uc = new USPOS(this); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            MainPanel.Controls.Clear(); // تنظيف

            MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void DateTimeTimer_Tick(object sender, EventArgs e)
        {
            lbdate.Text = DateTime.Now.ToString("yyyy/MM/dd");
            lbtime.Text = DateTime.Now.ToString("hh:mm");
        }

        private void btnproduct_Click(object sender, EventArgs e)
        {
            UCProducts_Variants uc = new UCProducts_Variants(); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            MainPanel.Controls.Clear(); // تنظيف

            MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void btnpurchase_Click(object sender, EventArgs e)
        {
            UCPurchaseDashBoard uc = new UCPurchaseDashBoard(this); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            MainPanel.Controls.Clear(); // تنظيف

            MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول

        }

        private void btnwarehouses_Click(object sender, EventArgs e)
        {
            UCWareHouse uc = new UCWareHouse(this); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            MainPanel.Controls.Clear(); // تنظيف

            MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void btnfinan_Click(object sender, EventArgs e)
        {
            UCFinancial uc = new UCFinancial(this); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            MainPanel.Controls.Clear(); // تنظيف

            MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void btncustomer_Click(object sender, EventArgs e)
        {
            UCCustomer uc = new UCCustomer(); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            MainPanel.Controls.Clear(); // تنظيف

            MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول

        }

        private void btnsup_Click(object sender, EventArgs e)
        {
            UCSuppliers uc = new UCSuppliers(); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            MainPanel.Controls.Clear(); // تنظيف

            MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            UCReports uc = new UCReports(this); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            MainPanel.Controls.Clear(); // تنظيف

            MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }



        private void
button1_ClickAi(
    object sender,
    EventArgs e
)
        {
            UCAI uc = new UCAI(); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            MainPanel.Controls.Clear(); // تنظيف

            MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void btnsystem_Click(object sender, EventArgs e)
        {

            UCSystem uc = new UCSystem(this); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            MainPanel.Controls.Clear(); // تنظيف

            MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول


        }
    }
}
