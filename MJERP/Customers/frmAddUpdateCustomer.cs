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

namespace MJERP.Customers
{
    public partial class frmAddUpdateCustomer : Form
    {
        private enum enMode { AddNew, Update }
        private enMode _Mode = enMode.AddNew;
        int _CustomerID = 0;
        private Customer _Customer;

        public event Action<int> OnCustomerSaved;

        public enum NotificationType
        {
            Success,   // إضافة
            Delete,    // حذف
            Update,    // تعديل
            Error      // خطأ
        }
        public void ShowNotification(string message, NotificationType type)
        {
            Panel pnlNotification = new Panel();
            Label lblMessage = new Label();
            Timer timer = new Timer();

            // إعداد الـ Panel
            pnlNotification.Height = 45;
            pnlNotification.Dock = DockStyle.Top;

            // اختيار اللون حسب النوع
            switch (type)
            {
                case NotificationType.Success:
                    pnlNotification.BackColor = Color.FromArgb(40, 167, 69); // أخضر
                    break;

                case NotificationType.Delete:
                    pnlNotification.BackColor = Color.FromArgb(220, 53, 69); // أحمر
                    break;

                case NotificationType.Update:
                    pnlNotification.BackColor = Color.FromArgb(255, 193, 7); // أصفر
                    break;

                case NotificationType.Error:
                    pnlNotification.BackColor = Color.FromArgb(108, 117, 125); // رمادي
                    break;
            }

            // إعداد النص
            lblMessage.Text = message;
            lblMessage.ForeColor = Color.White;
            lblMessage.Dock = DockStyle.Fill;
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblMessage.Font = new Font("Cairo", 10, FontStyle.Bold);

            pnlNotification.Controls.Add(lblMessage);
            this.Controls.Add(pnlNotification);
            pnlNotification.BringToFront();

            // المؤقت (يختفي بعد 3 ثواني)
            timer.Interval = 3000;
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                this.Controls.Remove(pnlNotification);
                pnlNotification.Dispose();
                timer.Dispose();
            };
            timer.Start();
        }

        public frmAddUpdateCustomer()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;

        }

        public frmAddUpdateCustomer(int id)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _CustomerID = id;
        }

        private void _RestDefultValues()
        {
            if (_Mode == enMode.Update)
            {
                this.Text = "تحديث بيانات الزبون";
                lbTitleInfo.Text = "تحديث بيانات الزبون";
            }
            else
            {
                lbTitleInfo.Text = "إضافة زبون جديد";
                this.Text = "إضافة زبون جديد";
                _Customer = new Customer();
            }

            ridyes.Checked = true;
            txbFirstName.Text = "";
            txbPhone.Text = "";
            txbAddress.Text = "";
            txtNotes.Text = "";
            errorPerson.Clear();

        }

        private void _LoadData()
        {
            _Customer = CustomerIService.GetCustomerByID(_CustomerID);
            if (_Customer == null)
            {
                MessageBox.Show("لا يوجد زبون بهذا المعرّف = " + _CustomerID,
                    "الزبون غير موجود",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            lbID.Text = _CustomerID.ToString();
            txbFirstName.Text = _Customer.FullName ?? "";
            txbPhone.Text = _Customer.Phone ?? "";
            txbAddress.Text = _Customer.Address ?? "";
            txtNotes.Text = _Customer.Notes ?? "";

            if (_Customer.IsActive == true)
                ridyes.Checked = true;
            else
                ridNo.Checked = true;

            // 🔒 حماية الزبون الافتراضي (نقدي / دفع إلكتروني) رقم 1 من التعطيل أو تغيير الاسم
            if (_Customer.CustomerID == 1 || (_Customer.FullName != null && _Customer.FullName.Contains("زبون نقدي")))
            {
                txbFirstName.Enabled = false;
                ridNo.Enabled = false;
            }
        }


        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void frmAddUpdateCustomer_Load(object sender, EventArgs e)
        {
            _RestDefultValues();
            if (_Mode == enMode.Update)
            {
                _LoadData();
            }
        }

        private bool _Validate()
        {
            errorPerson.Clear();
            bool isValid = true;
            string message = "هذا الحقل مطلوب!";

            if (string.IsNullOrWhiteSpace(txbFirstName.Text))
            {
                isValid = false;
                errorPerson.SetError(txbFirstName, message);
            }

            string phone = txbPhone.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone))
            {
                isValid = false;
                errorPerson.SetError(txbPhone, message);
            }
            else if (phone.Length < 10 || !phone.All(char.IsDigit))
            {
                isValid = false;
                errorPerson.SetError(txbPhone, "يجب إدخال رقم هاتف صحيح مكون من 10 إلى 11 رقماً!");
            }

            return isValid;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_Validate())
            {
                MessageBox.Show("عدّل الأخطاء قبل الحفظ.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                // 🔥 إنشاء الأوبجكت

                Customer customer =
                    new Customer();

                // 🔵 Update فقط

                if (_Mode == enMode.Update)
                {
                    customer.CustomerID =
                        _Customer.CustomerID;
                }

                customer.FullName =
                    txbFirstName.Text.Trim();

                customer.Phone =
                    txbPhone.Text.Trim();

                customer.Address =
                    txbAddress.Text.Trim();

                customer.Notes =
                    txtNotes.Text.Trim();

                customer.CreatedByUserID =
                    Session.CurrentUser.UserID;

                customer.CreatedDate =
                    DateTime.Now;

                customer.IsActive =
                    ridyes.Checked;

                CustomerIService service =
                    new CustomerIService();

                // 🟢 إضافة

                if (_Mode == enMode.AddNew)
                {
                    var addResult =
                        service.CreateCustomer
                        (
                            customer
                        );

                    if (addResult.Success)
                    {
                        lbID.Text =
                            addResult.Data.ToString();

                        _Mode = enMode.Update;

                        _Customer = customer;

                        customer.CustomerID =
                            addResult.Data;

                        lbTitleInfo.Text =
                            "تحديث بيانات الزبون";

                        this.Text =
                            "تحديث بيانات الزبون";

                        ShowNotification
                        (
                            addResult.Message,
                            NotificationType.Success
                        );

                        OnCustomerSaved
                            ?.Invoke(addResult.Data);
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

                // 🔵 تعديل

                else
                {
                    var updateResult =
                        service.UpdateCustomer
                        (
                            customer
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
