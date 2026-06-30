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
using MJERPBusinessLayer;
using MJERPBusinessLayer.Core;
using static MJERPBusinessLayer.Security;

namespace MJERP.Warehouses
{
    public partial class frmAddEditWareHouse : Form
    {
        public enum enMode { Add, Edit };

        public enMode _Mode = enMode.Add;

        private Warehouse _warehouses;
        private List<Branch> LBranches = new List<Branch>();



        private void LoadDataIncomboBranch()
        {
            comboBranch.Items.Clear();
            foreach (var item in BranchesService.GetAllBranches())
            {
                comboBranch.Items.Add(item);
            }
            if (comboBranch.Items.Count > 0)

                comboBranch.SelectedIndex = 0;
        }

        public frmAddEditWareHouse()
        {
            InitializeComponent();
            _Mode = enMode.Add;
        }
        public frmAddEditWareHouse(Warehouse warehouse)
        {
            InitializeComponent();
            _Mode = enMode.Edit;
            _warehouses = warehouse;
        }

        private void HandleScreen()
        {
            if(_Mode == enMode.Add)
            {
                lbtitle.Text = "أضافة مخزن";
                textBox1.Text = "???";
                txtWareHouseNAme.Clear();
                txtLocation.Clear();
                dataGridView1.Rows.Clear();

            }else
            {

                lbtitle.Text = "تعديل مخزن";

                textBox1.Text =
                    _warehouses.WarehouseID.ToString();

                txtWareHouseNAme.Text =
                    _warehouses.WarehouseName;

                txtLocation.Text =
                    _warehouses.Location;

                // 🔥 تحميل الفروع المرتبطة
                LBranches =
                    BranchWarehouseService
                    .GetBranchesByWarehouseID
                    (_warehouses.WarehouseID);

                dataGridView1.Rows.Clear();

                foreach (var item in LBranches)
                {
                    int rowIndex =
                        dataGridView1.Rows.Add();

                    var row =
                        dataGridView1.Rows[rowIndex];

                    row.Cells["BranchID"].Value =
                        item.BranchID;

                    row.Cells["BranchName"].Value =
                        item.Name;
                }
            }

        }
        private void frmAddEditWareHouse_Load(object sender, EventArgs e)
        {
            LoadDataIncomboBranch();

            HandleScreen();
        }

        private void btnAddBranch_Click
    (object sender, EventArgs e)
        {
            if (comboBranch.SelectedItem == null)
                return;

            Branch branch =
                (Branch)comboBranch.SelectedItem;

            // 🔥 منع التكرار
            bool exists =
                dataGridView1.Rows
                .Cast<DataGridViewRow>()
                .Any(r =>
                    r.Cells["BranchID"].Value != null &&
                    Convert.ToInt32
                    (
                        r.Cells["BranchID"].Value
                    ) == branch.BranchID);

            if (exists)
            {
                MessageBox.Show(
                    "الفرع مضاف مسبقاً");

                return;
            }

            int rowIndex =
                dataGridView1.Rows.Add();

            var row =
                dataGridView1.Rows[rowIndex];

            row.Cells["BranchID"].Value =
                branch.BranchID;

            row.Cells["BranchName"].Value =
                branch.Name;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 🔥 إنشاء الأوبجكت
                Warehouse warehouse =
                    new Warehouse();

                // 🟢 Edit فقط
                if (_Mode == enMode.Edit)
                {
                    warehouse.WarehouseID =
                        _warehouses.WarehouseID;
                }

                warehouse.WarehouseName =
                    txtWareHouseNAme.Text.Trim();

                warehouse.Location =
                    txtLocation.Text.Trim();

                // 🔥 الفروع
                List<int> branchIDs =
                    new List<int>();

                foreach (DataGridViewRow row
                         in dataGridView1.Rows)
                {
                    if (row.Cells["BranchID"].Value
                        != null)
                    {
                        branchIDs.Add
                        (
                            Convert.ToInt32
                            (
                                row.Cells["BranchID"].Value
                            )
                        );
                    }
                }

                WarehousesService service =
                    new WarehousesService();

                OperationResult result;

                // 🟢 إضافة
                if (_Mode == enMode.Add)
                {
                    result =
                        service.CreateWarehouse
                        (
                            warehouse,
                            branchIDs
                        );
                }

                // 🔵 تعديل
                else
                {
                    result =
                        service.UpdateWarehouse
                        (
                            warehouse,
                            branchIDs
                        );
                }

                MessageBox.Show(result.Message);

                if (result.Success)
                {
                    this.DialogResult =
                        DialogResult.OK;

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        
    }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
