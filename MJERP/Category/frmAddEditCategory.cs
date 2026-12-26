using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entities;
using MJERPBusinessLayer.Product_Engine;
using static MJERPBusinessLayer.Security;

namespace MJERP.Category
{
    public partial class frmAddEditCategory : Form
    {
        public enum enMode { Add, Edit };

        public enMode _Mode = enMode.Add;

        private Entities.Category _category;
        public frmAddEditCategory()
        {
            InitializeComponent();
            _Mode = enMode.Add;
        }

        public frmAddEditCategory(Entities.Category category)
        {
            InitializeComponent();
            _Mode = enMode.Edit;
            _category=category;

        }

        private void HandleScreen()
        {
            if (_Mode == enMode.Add)
            {
                label4.Text = "إضافة تصنيف";
            }
            else
            {
                label4.Text = "تعديل تصنيف";
                txtDes.Text = _category.Description ?? "";
                txtName.Text = _category.CategoryName ?? "";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم التصنيف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            CategoriesService categoriesService = new CategoriesService();

            Entities.Category category = new Entities.Category
            {
                CategoryName = txtName.Text.Trim(),
                Description = string.IsNullOrWhiteSpace(txtDes.Text) ? null : txtDes.Text.Trim(),
                CategoryID = (_Mode == enMode.Edit && _category != null) ? _category.CategoryID : 0,
                IsActive = (_Mode == enMode.Edit && _category != null) ? _category.IsActive : true
            };

            var result = (_Mode == enMode.Add)
                ? categoriesService.CreateCategory(category)
                : categoriesService.UpdateCategory(category);

            MessageBox.Show(result.Message);

            if (result.Success)
            {
                this.Close();
            }
        }

        private void frmAddEditCategory_Load(object sender, EventArgs e)
        {
            HandleScreen();
        }
    }
}
