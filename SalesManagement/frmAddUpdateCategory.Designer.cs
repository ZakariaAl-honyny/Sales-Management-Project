namespace SalesManagement
{
    partial class frmAddUpdateCategory
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            txtCategoryDescription = new TextBox();
            label4 = new Label();
            btnExit = new Button();
            btnAddUpdateCategory = new Button();
            txtCategoryName = new TextBox();
            txtCategoryID = new TextBox();
            label3 = new Label();
            label2 = new Label();
            lblTitle = new Label();
            errorProvider1 = new ErrorProvider(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGoldenrod;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(txtCategoryDescription);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(btnExit);
            panel1.Controls.Add(btnAddUpdateCategory);
            panel1.Controls.Add(txtCategoryName);
            panel1.Controls.Add(txtCategoryID);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(7);
            panel1.Size = new Size(830, 591);
            panel1.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(340, 10);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 150);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // txtCategoryDescription
            // 
            txtCategoryDescription.Location = new Point(149, 335);
            txtCategoryDescription.Multiline = true;
            txtCategoryDescription.Name = "txtCategoryDescription";
            txtCategoryDescription.PasswordChar = '*';
            txtCategoryDescription.Size = new Size(448, 150);
            txtCategoryDescription.TabIndex = 2;
            txtCategoryDescription.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(610, 335);
            label4.Name = "label4";
            label4.Size = new Size(167, 29);
            label4.TabIndex = 5;
            label4.Text = "تفاصيل التصنيف";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.DarkRed;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(307, 523);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(214, 54);
            btnExit.TabIndex = 4;
            btnExit.Text = "خروج";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnAddUpdateCategory
            // 
            btnAddUpdateCategory.BackColor = Color.ForestGreen;
            btnAddUpdateCategory.FlatStyle = FlatStyle.Flat;
            btnAddUpdateCategory.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddUpdateCategory.ForeColor = Color.White;
            btnAddUpdateCategory.Location = new Point(540, 523);
            btnAddUpdateCategory.Name = "btnAddUpdateCategory";
            btnAddUpdateCategory.Size = new Size(214, 54);
            btnAddUpdateCategory.TabIndex = 3;
            btnAddUpdateCategory.Text = "إضافة";
            btnAddUpdateCategory.UseVisualStyleBackColor = false;
            btnAddUpdateCategory.Click += btnAddUpdateCategory_Click;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(149, 285);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(448, 36);
            txtCategoryName.TabIndex = 1;
            txtCategoryName.Validating += txtCategoryName_Validating;
            // 
            // txtCategoryID
            // 
            txtCategoryID.BackColor = SystemColors.Window;
            txtCategoryID.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCategoryID.Location = new Point(149, 232);
            txtCategoryID.Name = "txtCategoryID";
            txtCategoryID.ReadOnly = true;
            txtCategoryID.Size = new Size(448, 36);
            txtCategoryID.TabIndex = 0;
            txtCategoryID.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(610, 289);
            label3.Name = "label3";
            label3.Size = new Size(144, 29);
            label3.TabIndex = 2;
            label3.Text = "أسم التصنيف";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(610, 236);
            label2.Name = "label2";
            label2.Size = new Size(133, 29);
            label2.TabIndex = 1;
            label2.Text = "رقم التصنيف";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Tahoma", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(234, 161);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(363, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "إضافة / تعديل تصنيف";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmAddUpdateCategory
            // 
            AutoScaleDimensions = new SizeF(13F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(830, 591);
            Controls.Add(panel1);
            Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmAddUpdateCategory";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "إضافة / تعديل تصنيف";
            Load += frmAddUpdateCategory_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtCategoryDescription;
        private Label label4;
        private Button btnExit;
        private Button btnAddUpdateCategory;
        private TextBox txtCategoryName;
        private TextBox txtCategoryID;
        private Label label3;
        private Label label2;
        private Label lblTitle;
        private PictureBox pictureBox1;
        private ErrorProvider errorProvider1;
    }
}