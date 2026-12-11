namespace DesktopApplicationProject_OOP
{
    partial class PatientForm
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
            lblHeading = new Label();
            btnAdd = new Button();
            btnView = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            btnExit = new Button();
            lblPatientID = new Label();
            lblPatientName = new Label();
            lblAge = new Label();
            lblGender = new Label();
            lblAddress = new Label();
            txtPatientID = new TextBox();
            txtPatientName = new TextBox();
            txtAge = new TextBox();
            txtAddress = new TextBox();
            cmbGender = new ComboBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            dvgPatients = new DataGridView();
            PatientID = new DataGridViewTextBoxColumn();
            PatientName = new DataGridViewTextBoxColumn();
            Age = new DataGridViewTextBoxColumn();
            Gender = new DataGridViewTextBoxColumn();
            Phone = new DataGridViewTextBoxColumn();
            Address = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dvgPatients).BeginInit();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.Location = new Point(494, 18);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(190, 32);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "PATIENT MENU";
            lblHeading.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(3, 435);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add Patient";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnView
            // 
            btnView.Location = new Point(135, 435);
            btnView.Name = "btnView";
            btnView.Size = new Size(127, 34);
            btnView.TabIndex = 2;
            btnView.Text = "View Patients";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(3, 485);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(155, 34);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update Patients";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(3, 536);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(139, 34);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete Patient";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += button4_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(164, 485);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(134, 34);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Search Patient";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(148, 536);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(14, 576);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(173, 34);
            btnExit.TabIndex = 7;
            btnExit.Text = "Back To Main Menu";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblPatientID
            // 
            lblPatientID.AutoSize = true;
            lblPatientID.Location = new Point(12, 102);
            lblPatientID.Name = "lblPatientID";
            lblPatientID.Size = new Size(88, 25);
            lblPatientID.TabIndex = 8;
            lblPatientID.Text = "Patient ID";
            // 
            // lblPatientName
            // 
            lblPatientName.AutoSize = true;
            lblPatientName.Location = new Point(3, 142);
            lblPatientName.Name = "lblPatientName";
            lblPatientName.Size = new Size(117, 25);
            lblPatientName.TabIndex = 9;
            lblPatientName.Text = "Patient Name";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(14, 181);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(44, 25);
            lblAge.TabIndex = 10;
            lblAge.Text = "Age";
            lblAge.Click += lblAge_Click;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(7, 224);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(69, 25);
            lblGender.TabIndex = 11;
            lblGender.Text = "Gender";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(12, 307);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(77, 25);
            lblAddress.TabIndex = 12;
            lblAddress.Text = "Address";
            // 
            // txtPatientID
            // 
            txtPatientID.Location = new Point(125, 96);
            txtPatientID.Name = "txtPatientID";
            txtPatientID.ReadOnly = true;
            txtPatientID.Size = new Size(150, 31);
            txtPatientID.TabIndex = 13;
            // 
            // txtPatientName
            // 
            txtPatientName.Location = new Point(125, 138);
            txtPatientName.Name = "txtPatientName";
            txtPatientName.Size = new Size(150, 31);
            txtPatientName.TabIndex = 14;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(125, 178);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(150, 31);
            txtAge.TabIndex = 15;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(125, 304);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(150, 31);
            txtAddress.TabIndex = 17;
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbGender.Location = new Point(125, 216);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(182, 33);
            cmbGender.TabIndex = 18;
            cmbGender.SelectedIndexChanged += cmbGender_SelectedIndexChanged;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(14, 264);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(62, 25);
            lblPhone.TabIndex = 19;
            lblPhone.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(125, 258);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(150, 31);
            txtPhone.TabIndex = 20;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // dvgPatients
            // 
            dvgPatients.AllowUserToAddRows = false;
            dvgPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgPatients.Columns.AddRange(new DataGridViewColumn[] { PatientID, PatientName, Age, Gender, Phone, Address });
            dvgPatients.Location = new Point(313, 75);
            dvgPatients.MultiSelect = false;
            dvgPatients.Name = "dvgPatients";
            dvgPatients.ReadOnly = true;
            dvgPatients.RowHeadersWidth = 62;
            dvgPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgPatients.Size = new Size(835, 343);
            dvgPatients.TabIndex = 21;
            dvgPatients.CellClick += dvgPatients_CellClick;
            // 
            // PatientID
            // 
            PatientID.DataPropertyName = "PatientID";
            PatientID.HeaderText = "Patient ID";
            PatientID.MinimumWidth = 8;
            PatientID.Name = "PatientID";
            PatientID.ReadOnly = true;
            // 
            // PatientName
            // 
            PatientName.DataPropertyName = "PatientName";
            PatientName.HeaderText = "Patient Name";
            PatientName.MinimumWidth = 8;
            PatientName.Name = "PatientName";
            PatientName.ReadOnly = true;
            // 
            // Age
            // 
            Age.DataPropertyName = "Age";
            Age.HeaderText = "Age";
            Age.MinimumWidth = 8;
            Age.Name = "Age";
            Age.ReadOnly = true;
            // 
            // Gender
            // 
            Gender.DataPropertyName = "Gender";
            Gender.HeaderText = "Gender";
            Gender.MinimumWidth = 8;
            Gender.Name = "Gender";
            Gender.ReadOnly = true;
            // 
            // Phone
            // 
            Phone.DataPropertyName = "Phone";
            Phone.HeaderText = "Phone";
            Phone.MinimumWidth = 8;
            Phone.Name = "Phone";
            Phone.ReadOnly = true;
            // 
            // Address
            // 
            Address.DataPropertyName = "Address";
            Address.HeaderText = "Address";
            Address.MinimumWidth = 8;
            Address.Name = "Address";
            Address.ReadOnly = true;
            // 
            // PatientForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1222, 653);
            Controls.Add(dvgPatients);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(cmbGender);
            Controls.Add(txtAddress);
            Controls.Add(txtAge);
            Controls.Add(txtPatientName);
            Controls.Add(txtPatientID);
            Controls.Add(lblAddress);
            Controls.Add(lblGender);
            Controls.Add(lblAge);
            Controls.Add(lblPatientName);
            Controls.Add(lblPatientID);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnView);
            Controls.Add(btnAdd);
            Controls.Add(lblHeading);
            Name = "PatientForm";
            Text = "PatientForm";
            ((System.ComponentModel.ISupportInitialize)dvgPatients).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Button btnAdd;
        private Button btnView;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private Button btnExit;
        private Label lblPatientID;
        private Label lblPatientName;
        private Label lblAge;
        private Label lblGender;
        private Label lblAddress;
        private TextBox txtPatientID;
        private TextBox txtPatientName;
        private TextBox txtAge;
        private TextBox txtAddress;
        private ComboBox cmbGender;
        private Label lblPhone;
        private TextBox txtPhone;
        private DataGridView dvgPatients;
        private DataGridViewTextBoxColumn PatientID;
        private DataGridViewTextBoxColumn PatientName;
        private DataGridViewTextBoxColumn Age;
        private DataGridViewTextBoxColumn Gender;
        private DataGridViewTextBoxColumn Phone;
        private DataGridViewTextBoxColumn Address;
    }
}