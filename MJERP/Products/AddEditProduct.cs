using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entities;
using MJERPBusinessLayer.Product_Engine;
using static MJERPBusinessLayer.Security;

namespace MJERP.Products
{
    public partial class frmAddEditProduct : Form
    {
        public enum enMode { Add, Edit };

        public enMode _Mode = enMode.Add;

        private Product _product;
        public frmAddEditProduct()
        {
            InitializeComponent();
            _Mode = enMode.Add;
        }

        public frmAddEditProduct(Product product)
        {
            InitializeComponent();
            _Mode = enMode.Edit;
            _product = product;
        }
        private void LoadDataIncomboCategory()
        {
            comboCategory.Items.Clear();
            foreach (var item in CategoriesService.GetAllCategories())
            {
                comboCategory.Items.Add(item);
            }
            if (comboCategory.Items.Count > 0)

                comboCategory.SelectedIndex = 0;
        }
        private void LoadDataIncomboUnits()
        {
            comboUnit.Items.Clear();
            foreach (var item in UnitsService.GetAllUnits())
            {
                comboUnit.Items.Add(item);
            }
            if (comboUnit.Items.Count > 0)

                comboUnit.SelectedIndex = 0;
        }

        private void SelectCategoryByID(int categoryId)
        {
            for (int i = 0; i < comboCategory.Items.Count; i++)
            {
                var item = (Entities.Category)comboCategory.Items[i];

                if (item.CategoryID == categoryId)
                {
                    comboCategory.SelectedIndex = i;
                    return;
                }
            }
        }


        private void SelectUnitByID(int UnitId)
        {
            for (int i = 0; i < comboUnit.Items.Count; i++)
            {
                var item = (Unit)comboUnit.Items[i];

                if (item.UnitID == UnitId)
                {
                    comboUnit.SelectedIndex = i;
                    return;
                }
            }
        }
        private void HandleScreen()
        {
            if(_Mode == enMode.Add)
            {
                label4.Text = "أضافه منتج";
            }else
            {
                label4.Text = "تعديل منتج";
                txtProductName.Text = _product.ProductName;
                SelectCategoryByID(_product.CategoryID);
                SelectUnitByID(_product.BaseUnitID);


            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddEditProduct_Load(object sender, EventArgs e)
        {
            LoadDataIncomboUnits();
            LoadDataIncomboCategory();
            HandleScreen();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var unit =(Unit)comboUnit.SelectedItem;
            var category = (Entities.Category)comboCategory.SelectedItem;

            ProductsService productsService = new ProductsService();
            Product product;

            if (_product != null)
            {
                 product = new Product
                {
                    ProductName = txtProductName.Text,
                    CategoryID = category.CategoryID,
                    BaseUnitID = unit.UnitID,
                    CreatedByUserID = Session.CurrentUser.UserID,

                    ProductID = _product.ProductID


                };
            }
            else
            {
                 product = new Product
                {
                    ProductName = txtProductName.Text,
                    CategoryID = category.CategoryID,
                    BaseUnitID = unit.UnitID,
                    CreatedByUserID = Session.CurrentUser.UserID,

                };
            }

            if (_Mode == enMode.Add)
            {
                var result = productsService.CreateProduct(product);

                if (!result.Success)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                else
                    MessageBox.Show(result.Message);
            }else
            {
                var result = productsService.UpdateProduct(product);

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
    }
}
