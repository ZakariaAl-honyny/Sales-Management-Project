using Microsoft.VisualBasic.ApplicationServices;
using SalesManagement.Busniess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalesManagement
{
    public partial class frmAddUpdateCategory : Form
    {

        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, int? UserID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int _CategoryID = -1;
        private clsCategory _Category = null!;

        public frmAddUpdateCategory()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }

        public frmAddUpdateCategory(int CategoryID)
        {
            InitializeComponent();

            _CategoryID = CategoryID;
            _Mode = enMode.Update;
        }

        #region Methods

        private void _ResetDefualtValues()
        {

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "إضافة تصنيف جديد";
                this.Text = "إضافة تصنيف جديد";
                _Category = new clsCategory();

            }
            else
            {
                lblTitle.Text = "تعديل تصنيف";
                this.Text = "تعديل تصنيف";

                btnAddUpdateCategory.Enabled = true;

            }

            txtCategoryID.Text = "0";
            txtCategoryName.Text = "";
            txtCategoryDescription.Text = "";

        }

        private void _LoadData()
        {

            _Category = clsCategory.FindByCategoryID(_CategoryID);

            if (_Category == null)
            {
                MessageBox.Show("هذهي الشاشة سوف يتم اغلاقها اجبارين بسبب انه لا يوجد تصنيف بهذا الرقم = " + _CategoryID);
                this.Close();

                return;
            }


            txtCategoryID.Text = _Category.CategoryID.ToString();
            txtCategoryName.Text = _Category.CategoryName;
            txtCategoryDescription.Text = _Category.CategoryDescription;

        }

        #endregion

        #region Events
        private void frmAddUpdateCategory_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }


        #endregion

        private void btnAddUpdateCategory_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {

                MessageBox.Show("بعض الحقول المطلوبة فارغة لا يمكنك الاستمرار, قم تأشير على العلامة الحمراء رمعرفة الخطاء", "خطاء البيانات ناقصة",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;

            }


            _Category.CategoryID = Convert.ToInt32(txtCategoryID.Text);
            _Category.CategoryName = txtCategoryName.Text.Trim().Replace("'", "");
            _Category.CategoryDescription = txtCategoryDescription.Text.Trim().Replace("'", "");



            if (_Category.Save())
            {
                txtCategoryID.Text = _Category.CategoryID.ToString();

                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "تعديل تصنيف";
                this.Text = "تعديل تصنيف";
                btnAddUpdateCategory.Text = "تعديل";

                MessageBox.Show("تم حفظ بيانات النصنيف بنجاح.", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Trigger the event to send data back to caller Form
                DataBack?.Invoke(this, _CategoryID);

            }
            else
                MessageBox.Show("لم تم حفظ بيانات النصنيف", "خطاء", MessageBoxButtons.OK, MessageBoxIcon.Error);


            


        }

        private void txtCategoryName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtCategoryName.Text.Trim()))
            {
                e.Cancel = true;
                //txtCategoryName.Focus();
                errorProvider1.SetError(txtCategoryName, "أسم التصنيف لا يمكن ان يكون فارغا");
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtCategoryName, null);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
