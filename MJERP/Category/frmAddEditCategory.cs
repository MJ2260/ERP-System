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
            if(_Mode == enMode.Add)
            {
                label4.Text = "اضافه تصنيف";
            }else
            {
                label4.Text = "تعديل تصنيف";
                txtDes.Text = _category.Description;
                txtName.Text = _category.CategoryName;

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            CategoriesService categoriesService = new CategoriesService();
              Entities.Category category;

            if (_category != null)
            {
                category = new Entities.Category
                {
                    CategoryName = txtName.Text,
                    CategoryID = _category.CategoryID,
                    Description = txtDes.Text
                   
                };
            }
            else
            {
                category = new Entities.Category
                {
                    CategoryName = txtName.Text,
                    Description = txtDes.Text

                };
            }

            if (_Mode == enMode.Add)
            {
                var result = categoriesService.CreateCategory(category);

                if (!result.Success)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                else
                    MessageBox.Show(result.Message);
            }
            else
            {
                var result = categoriesService.UpdateCategory(category);

                if (!result.Success)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                else
                    MessageBox.Show(result.Message);
            }
            this.Close();
        }

        private void frmAddEditCategory_Load(object sender, EventArgs e)
        {
            HandleScreen();
        }
    }
}
