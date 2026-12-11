namespace DesktopApplicationProject_OOP
{
    partial class DoctorForm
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
            lblDoctorID = new Label();
            lblDoctorName = new Label();
            lblSpecialization = new Label();
            lblPhone = new Label();
            lblGender = new Label();
            lblConsultationFee = new Label();
            txtDoctorID = new TextBox();
            txtDoctorName = new TextBox();
            txtSpecialization = new TextBox();
            txtPhone = new TextBox();
            txtConsultationFee = new TextBox();
            cmbGender = new ComboBox();
            btnAdd = new Button();
            btnView = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            btnExit = new Button();
            dvgDoctors = new DataGridView();
            DoctorID = new DataGridViewTextBoxColumn();
            DoctorName = new DataGridViewTextBoxColumn();
            Specialization = new DataGridViewTextBoxColumn();
            Phone = new DataGridViewTextBoxColumn();
            Gender = new DataGridViewTextBoxColumn();
            ConsultationFee = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dvgDoctors).BeginInit();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.Location = new Point(294, 23);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(191, 32);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "DOCTOR MENU";
            lblHeading.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblDoctorID
            // 
            lblDoctorID.AutoSize = true;
            lblDoctorID.Location = new Point(12, 73);
            lblDoctorID.Name = "lblDoctorID";
            lblDoctorID.Size = new Size(90, 25);
            lblDoctorID.TabIndex = 1;
            lblDoctorID.Text = "Doctor ID";
            // 
            // lblDoctorName
            // 
            lblDoctorName.AutoSize = true;
            lblDoctorName.Location = new Point(10, 111);
            lblDoctorName.Name = "lblDoctorName";
            lblDoctorName.Size = new Size(119, 25);
            lblDoctorName.TabIndex = 2;
            lblDoctorName.Text = "Doctor Name";
            // 
            // lblSpecialization
            // 
            lblSpecialization.AutoSize = true;
            lblSpecialization.Location = new Point(12, 148);
            lblSpecialization.Name = "lblSpecialization";
            lblSpecialization.Size = new Size(119, 25);
            lblSpecialization.TabIndex = 3;
            lblSpecialization.Text = "Specialization";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(10, 188);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(62, 25);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Phone";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(12, 230);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(69, 25);
            lblGender.TabIndex = 5;
            lblGender.Text = "Gender";
            // 
            // lblConsultationFee
            // 
            lblConsultationFee.AutoSize = true;
            lblConsultationFee.Location = new Point(12, 275);
            lblConsultationFee.Name = "lblConsultationFee";
            lblConsultationFee.Size = new Size(144, 25);
            lblConsultationFee.TabIndex = 6;
            lblConsultationFee.Text = "Consultation Fee";
            // 
            // txtDoctorID
            // 
            txtDoctorID.Location = new Point(135, 70);
            txtDoctorID.Name = "txtDoctorID";
            txtDoctorID.ReadOnly = true;
            txtDoctorID.Size = new Size(150, 31);
            txtDoctorID.TabIndex = 7;
            // 
            // txtDoctorName
            // 
            txtDoctorName.Location = new Point(135, 108);
            txtDoctorName.Name = "txtDoctorName";
            txtDoctorName.Size = new Size(150, 31);
            txtDoctorName.TabIndex = 8;
            // 
            // txtSpecialization
            // 
            txtSpecialization.Location = new Point(135, 148);
            txtSpecialization.Name = "txtSpecialization";
            txtSpecialization.Size = new Size(150, 31);
            txtSpecialization.TabIndex = 9;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(135, 188);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(150, 31);
            txtPhone.TabIndex = 10;
            // 
            // txtConsultationFee
            // 
            txtConsultationFee.Location = new Point(162, 275);
            txtConsultationFee.Name = "txtConsultationFee";
            txtConsultationFee.Size = new Size(150, 31);
            txtConsultationFee.TabIndex = 11;
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbGender.Location = new Point(135, 227);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(182, 33);
            cmbGender.TabIndex = 12;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(28, 386);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(128, 34);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "Add Doctor";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnView
            // 
            btnView.Location = new Point(184, 386);
            btnView.Name = "btnView";
            btnView.Size = new Size(133, 34);
            btnView.TabIndex = 14;
            btnView.Text = "View Doctors";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(28, 441);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(150, 34);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Update Doctor";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(200, 441);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(133, 34);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "Delete Doctor";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(28, 498);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(142, 34);
            btnSearch.TabIndex = 17;
            btnSearch.Text = "Search Doctor";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(184, 498);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 18;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(84, 551);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(181, 34);
            btnExit.TabIndex = 19;
            btnExit.Text = "Back To Main Menu";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // dvgDoctors
            // 
            dvgDoctors.AllowUserToAddRows = false;
            dvgDoctors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgDoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgDoctors.Columns.AddRange(new DataGridViewColumn[] { DoctorID, DoctorName, Specialization, Phone, Gender, ConsultationFee });
            dvgDoctors.Location = new Point(339, 81);
            dvgDoctors.MultiSelect = false;
            dvgDoctors.Name = "dvgDoctors";
            dvgDoctors.ReadOnly = true;
            dvgDoctors.RowHeadersWidth = 62;
            dvgDoctors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgDoctors.Size = new Size(820, 479);
            dvgDoctors.TabIndex = 20;
            dvgDoctors.CellClick += dvgDoctors_CellClick;
            dvgDoctors.CellContentClick += dvgDoctors_CellContentClick;
            // 
            // DoctorID
            // 
            DoctorID.DataPropertyName = "Doctor ID";
            DoctorID.HeaderText = "DoctorID";
            DoctorID.MinimumWidth = 8;
            DoctorID.Name = "DoctorID";
            DoctorID.ReadOnly = true;
            // 
            // DoctorName
            // 
            DoctorName.DataPropertyName = "DoctorName";
            DoctorName.HeaderText = "Doctor Name";
            DoctorName.MinimumWidth = 8;
            DoctorName.Name = "DoctorName";
            DoctorName.ReadOnly = true;
            // 
            // Specialization
            // 
            Specialization.DataPropertyName = "Specialization";
            Specialization.HeaderText = "Specialization";
            Specialization.MinimumWidth = 8;
            Specialization.Name = "Specialization";
            Specialization.ReadOnly = true;
            // 
            // Phone
            // 
            Phone.DataPropertyName = "Phone";
            Phone.HeaderText = "Phone";
            Phone.MinimumWidth = 8;
            Phone.Name = "Phone";
            Phone.ReadOnly = true;
            // 
            // Gender
            // 
            Gender.DataPropertyName = "Gender";
            Gender.HeaderText = "Gender";
            Gender.MinimumWidth = 8;
            Gender.Name = "Gender";
            Gender.ReadOnly = true;
            // 
            // ConsultationFee
            // 
            ConsultationFee.DataPropertyName = "ConsultationFee";
            ConsultationFee.HeaderText = "Consultation Fee";
            ConsultationFee.MinimumWidth = 8;
            ConsultationFee.Name = "ConsultationFee";
            ConsultationFee.ReadOnly = true;
            // 
            // DoctorForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1171, 606);
            Controls.Add(dvgDoctors);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnView);
            Controls.Add(btnAdd);
            Controls.Add(cmbGender);
            Controls.Add(txtConsultationFee);
            Controls.Add(txtPhone);
            Controls.Add(txtSpecialization);
            Controls.Add(txtDoctorName);
            Controls.Add(txtDoctorID);
            Controls.Add(lblConsultationFee);
            Controls.Add(lblGender);
            Controls.Add(lblPhone);
            Controls.Add(lblSpecialization);
            Controls.Add(lblDoctorName);
            Controls.Add(lblDoctorID);
            Controls.Add(lblHeading);
            Name = "DoctorForm";
            Text = "DoctorForm";
            ((System.ComponentModel.ISupportInitialize)dvgDoctors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Label lblDoctorID;
        private Label lblDoctorName;
        private Label lblSpecialization;
        private Label lblPhone;
        private Label lblGender;
        private Label lblConsultationFee;
        private TextBox txtDoctorID;
        private TextBox txtDoctorName;
        private TextBox txtSpecialization;
        private TextBox txtPhone;
        private TextBox txtConsultationFee;
        private ComboBox cmbGender;
        private Button btnAdd;
        private Button btnView;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private Button btnExit;
        private DataGridView dvgDoctors;
        private DataGridViewTextBoxColumn DoctorID;
        private DataGridViewTextBoxColumn DoctorName;
        private DataGridViewTextBoxColumn Specialization;
        private DataGridViewTextBoxColumn Phone;
        private DataGridViewTextBoxColumn Gender;
        private DataGridViewTextBoxColumn ConsultationFee;
    }
}