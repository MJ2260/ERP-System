using System;
using System.Drawing;
using System.Windows.Forms;
using Entities;
using MJERPBusinessLayer;
using static MJERPBusinessLayer.Security;

namespace MJERP.Suppliers
{
    public partial class frmAddUpdateSupplier : Form
    {
            private enum enMode
            {
                AddNew,
                Update
            }

            private enMode _Mode =
                enMode.AddNew;

            private int _SupplierID = 0;

            private Supplier _Supplier;

            public event Action<int>
                OnSupplierSaved;

            public enum NotificationType
            {
                Success,
                Delete,
                Update,
                Error
            }

            public frmAddUpdateSupplier()
            {
                InitializeComponent();

                _Mode =
                    enMode.AddNew;
            }

            public frmAddUpdateSupplier(int id)
            {
                InitializeComponent();

                _Mode =
                    enMode.Update;

                _SupplierID = id;
            }

            public void ShowNotification
            (
                string message,
                NotificationType type
            )
            {
                Panel pnlNotification =
                    new Panel();

                Label lblMessage =
                    new Label();

                Timer timer =
                    new Timer();

                pnlNotification.Height = 45;

                pnlNotification.Dock =
                    DockStyle.Top;

                switch (type)
                {
                    case NotificationType.Success:

                        pnlNotification.BackColor =
                            Color.FromArgb(40, 167, 69);

                        break;

                    case NotificationType.Delete:

                        pnlNotification.BackColor =
                            Color.FromArgb(220, 53, 69);

                        break;

                    case NotificationType.Update:

                        pnlNotification.BackColor =
                            Color.FromArgb(255, 193, 7);

                        break;

                    case NotificationType.Error:

                        pnlNotification.BackColor =
                            Color.FromArgb(108, 117, 125);

                        break;
                }

                lblMessage.Text = message;

                lblMessage.ForeColor =
                    Color.White;

                lblMessage.Dock =
                    DockStyle.Fill;

                lblMessage.TextAlign =
                    ContentAlignment.MiddleCenter;

                lblMessage.Font =
                    new Font
                    (
                        "Cairo",
                        10,
                        FontStyle.Bold
                    );

                pnlNotification.Controls
                    .Add(lblMessage);

                this.Controls
                    .Add(pnlNotification);

                pnlNotification.BringToFront();

                timer.Interval = 3000;

                timer.Tick += (s, e) =>
                {
                    timer.Stop();

                    this.Controls
                        .Remove(pnlNotification);

                    pnlNotification.Dispose();

                    timer.Dispose();
                };

                timer.Start();
            }

            private void _RestDefaultValues()
            {
                if (_Mode == enMode.Update)
                {
                    this.Text =
                        "تحديث بيانات المورد";

                    lbTitleInfo.Text =
                        "تحديث بيانات المورد";
                }
                else
                {
                    this.Text =
                        "إضافة مورد جديد";

                    lbTitleInfo.Text =
                        "إضافة مورد جديد";

                    _Supplier =
                        new Supplier();
                }

                lbID.Text = "[????]";

                txtSupplierName.Text = "";

                txtPhone.Text = "";

                txtAddress.Text = "";

                txtNotes.Text = "";

                rbYes.Checked = true;
            }

            private void _LoadData()
            {
                _Supplier =
                    SuppliersService
                    .GetSupplierByID(_SupplierID);

                if (_Supplier == null)
                {
                    MessageBox.Show
                    (
                        "لا يوجد مورد بهذا المعرّف = "
                        + _SupplierID,

                        "المورد غير موجود",

                        MessageBoxButtons.OK,

                        MessageBoxIcon.Exclamation
                    );

                    this.Close();

                    return;
                }

                lbID.Text =
                    _Supplier.SupplierID
                    .ToString();

                txtSupplierName.Text =
                    _Supplier.SupplierName;

                txtPhone.Text =
                    _Supplier.Phone;

                txtAddress.Text =
                    _Supplier.Address;

                txtNotes.Text =
                    _Supplier.Notes;

                if (_Supplier.IsActive)
                {
                    rbYes.Checked = true;
                }
                else
                {
                    rbNo.Checked = true;
                }
            }

            private bool _Validate()
            {
                bool isValid = true;

                errorProvider1.Clear();

                if
                (
                    string.IsNullOrWhiteSpace
                    (
                        txtSupplierName.Text
                    )
                )
                {
                    isValid = false;

                    errorProvider1.SetError
                    (
                        txtSupplierName,
                        "اسم المورد مطلوب!"
                    );
                }

                return isValid;
            }

            private void frmAddUpdateSupplier_Load
            (
                object sender,
                EventArgs e
            )
            {
                _RestDefaultValues();

                if (_Mode == enMode.Update)
                {
                    _LoadData();
                }
            }


        private void btnSave_Click_1(object sender, EventArgs e)
        {

            if (!_Validate())
            {
                MessageBox.Show
                (
                    "عدّل الأخطاء قبل الحفظ.",

                    "تنبيه",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                Supplier supplier =
                    new Supplier();

                if (_Mode == enMode.Update)
                {
                    supplier.SupplierID =
                        _Supplier.SupplierID;
                }

                supplier.SupplierName =
                    txtSupplierName.Text
                    .Trim();

                supplier.Phone =
                    txtPhone.Text.Trim();

                supplier.Address =
                    txtAddress.Text.Trim();

                supplier.Notes =
                    txtNotes.Text.Trim();

                supplier.IsActive =
                    rbYes.Checked;

                supplier.CreatedDate =
                    DateTime.Now;

                supplier.CreatedByUserID =
                    Session.CurrentUser.UserID;

                SuppliersService service =
                    new SuppliersService();

                // 🟢 Add

                if (_Mode == enMode.AddNew)
                {
                    var addResult =
                        service.CreateSupplier
                        (
                            supplier
                        );

                    if (addResult.Success)
                    {
                        _Mode =
                            enMode.Update;

                        _Supplier =
                            supplier;

                        ShowNotification
                        (
                            addResult.Message,
                            NotificationType.Success
                        );

                        lbTitleInfo.Text =
                            "تحديث بيانات المورد";

                        this.Text =
                            "تحديث بيانات المورد";
                    }
                    else
                    {
                        ShowNotification
                        (
                            addResult.Message,
                            NotificationType.Error
                        );
                    }
                }

                // 🔵 Update

                else
                {
                    var updateResult =
                        service.UpdateSupplier
                        (
                            supplier
                        );

                    if (updateResult.Success)
                    {
                        ShowNotification
                        (
                            updateResult.Message,
                            NotificationType.Update
                        );
                    }
                    else
                    {
                        ShowNotification
                        (
                            updateResult.Message,
                            NotificationType.Error
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    }
   
