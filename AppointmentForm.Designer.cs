namespace DesktopApplicationProject_OOP
{
    partial class AppointmentForm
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
            lblTitle = new Label();
            lblAppointmentID = new Label();
            txtAppointmentID = new TextBox();
            lblPatient = new Label();
            cmbPatient = new ComboBox();
            lblDoctor = new Label();
            cmbDoctor = new ComboBox();
            lblAppointmentDate = new Label();
            dtpAppointmentDate = new DateTimePicker();
            lblAppointmentTime = new Label();
            dtpAppointmentTime = new DateTimePicker();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblReason = new Label();
            txtReason = new TextBox();
            dvgAppointment = new DataGridView();
            AppointmentID = new DataGridViewTextBoxColumn();
            PatientID = new DataGridViewTextBoxColumn();
            DoctorID = new DataGridViewTextBoxColumn();
            AppointmentDate = new DataGridViewTextBoxColumn();
            AppointmentTime = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            Reason = new DataGridViewTextBoxColumn();
            btnAdd = new Button();
            btnView = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            btnExit = new Button();
            txtSearchAppointmentID = new TextBox();
            lblSearchAppointmentID = new Label();
            ((System.ComponentModel.ISupportInitialize)dvgAppointment).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(274, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(268, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "APPOINTMENT MENU";
            // 
            // lblAppointmentID
            // 
            lblAppointmentID.AutoSize = true;
            lblAppointmentID.Location = new Point(14, 77);
            lblAppointmentID.Name = "lblAppointmentID";
            lblAppointmentID.Size = new Size(141, 25);
            lblAppointmentID.TabIndex = 1;
            lblAppointmentID.Text = "Appointment ID";
            // 
            // txtAppointmentID
            // 
            txtAppointmentID.Location = new Point(191, 74);
            txtAppointmentID.Name = "txtAppointmentID";
            txtAppointmentID.ReadOnly = true;
            txtAppointmentID.Size = new Size(150, 31);
            txtAppointmentID.TabIndex = 2;
            // 
            // lblPatient
            // 
            lblPatient.AutoSize = true;
            lblPatient.Location = new Point(14, 178);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new Size(116, 25);
            lblPatient.TabIndex = 3;
            lblPatient.Text = "Select Patient";
            // 
            // cmbPatient
            // 
            cmbPatient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPatient.FormattingEnabled = true;
            cmbPatient.Location = new Point(191, 175);
            cmbPatient.Name = "cmbPatient";
            cmbPatient.Size = new Size(182, 33);
            cmbPatient.TabIndex = 4;
            cmbPatient.SelectedIndexChanged += cmbPatient_SelectedIndexChanged;
            // 
            // lblDoctor
            // 
            lblDoctor.AutoSize = true;
            lblDoctor.Location = new Point(14, 230);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(118, 25);
            lblDoctor.TabIndex = 5;
            lblDoctor.Text = "Select Doctor";
            lblDoctor.Click += lblDoctor_Click;
            // 
            // cmbDoctor
            // 
            cmbDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDoctor.FormattingEnabled = true;
            cmbDoctor.Location = new Point(191, 227);
            cmbDoctor.Name = "cmbDoctor";
            cmbDoctor.Size = new Size(182, 33);
            cmbDoctor.TabIndex = 6;
            // 
            // lblAppointmentDate
            // 
            lblAppointmentDate.AutoSize = true;
            lblAppointmentDate.Location = new Point(12, 286);
            lblAppointmentDate.Name = "lblAppointmentDate";
            lblAppointmentDate.Size = new Size(160, 25);
            lblAppointmentDate.TabIndex = 7;
            lblAppointmentDate.Text = "Appointment Date";
            // 
            // dtpAppointmentDate
            // 
            dtpAppointmentDate.Format = DateTimePickerFormat.Short;
            dtpAppointmentDate.Location = new Point(191, 281);
            dtpAppointmentDate.Name = "dtpAppointmentDate";
            dtpAppointmentDate.Size = new Size(177, 31);
            dtpAppointmentDate.TabIndex = 8;
            // 
            // lblAppointmentTime
            // 
            lblAppointmentTime.AutoSize = true;
            lblAppointmentTime.Location = new Point(11, 335);
            lblAppointmentTime.Name = "lblAppointmentTime";
            lblAppointmentTime.Size = new Size(161, 25);
            lblAppointmentTime.TabIndex = 9;
            lblAppointmentTime.Text = "Appointment Time";
            // 
            // dtpAppointmentTime
            // 
            dtpAppointmentTime.Format = DateTimePickerFormat.Time;
            dtpAppointmentTime.Location = new Point(191, 330);
            dtpAppointmentTime.Name = "dtpAppointmentTime";
            dtpAppointmentTime.ShowUpDown = true;
            dtpAppointmentTime.Size = new Size(172, 31);
            dtpAppointmentTime.TabIndex = 10;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(17, 382);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 25);
            lblStatus.TabIndex = 11;
            lblStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(111, 379);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(182, 33);
            cmbStatus.TabIndex = 12;
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Location = new Point(17, 422);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(69, 25);
            lblReason.TabIndex = 13;
            lblReason.Text = "Reason";
            // 
            // txtReason
            // 
            txtReason.Location = new Point(111, 419);
            txtReason.MaxLength = 200;
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(167, 46);
            txtReason.TabIndex = 14;
            // 
            // dvgAppointment
            // 
            dvgAppointment.AllowUserToAddRows = false;
            dvgAppointment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgAppointment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgAppointment.Columns.AddRange(new DataGridViewColumn[] { AppointmentID, PatientID, DoctorID, AppointmentDate, AppointmentTime, Status, Reason });
            dvgAppointment.Location = new Point(392, 92);
            dvgAppointment.MultiSelect = false;
            dvgAppointment.Name = "dvgAppointment";
            dvgAppointment.ReadOnly = true;
            dvgAppointment.RowHeadersWidth = 62;
            dvgAppointment.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgAppointment.Size = new Size(893, 365);
            dvgAppointment.TabIndex = 15;
            dvgAppointment.CellClick += dvgAppointment_CellClick;
            // 
            // AppointmentID
            // 
            AppointmentID.DataPropertyName = "AppointmentID";
            AppointmentID.HeaderText = "Appointment ID";
            AppointmentID.MinimumWidth = 8;
            AppointmentID.Name = "AppointmentID";
            AppointmentID.ReadOnly = true;
            // 
            // PatientID
            // 
            PatientID.DataPropertyName = "PatientID";
            PatientID.HeaderText = "Patient ID";
            PatientID.MinimumWidth = 8;
            PatientID.Name = "PatientID";
            PatientID.ReadOnly = true;
            // 
            // DoctorID
            // 
            DoctorID.DataPropertyName = "DoctorID";
            DoctorID.HeaderText = "Doctor ID";
            DoctorID.MinimumWidth = 8;
            DoctorID.Name = "DoctorID";
            DoctorID.ReadOnly = true;
            // 
            // AppointmentDate
            // 
            AppointmentDate.DataPropertyName = "AppointmentDate";
            AppointmentDate.HeaderText = "Appointment Date";
            AppointmentDate.MinimumWidth = 8;
            AppointmentDate.Name = "AppointmentDate";
            AppointmentDate.ReadOnly = true;
            // 
            // AppointmentTime
            // 
            AppointmentTime.DataPropertyName = "AppointmentTime";
            AppointmentTime.HeaderText = "Appointment Time";
            AppointmentTime.MinimumWidth = 8;
            AppointmentTime.Name = "AppointmentTime";
            AppointmentTime.ReadOnly = true;
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            Status.HeaderText = "Status";
            Status.MinimumWidth = 8;
            Status.Name = "Status";
            Status.ReadOnly = true;
            // 
            // Reason
            // 
            Reason.DataPropertyName = "Reason";
            Reason.HeaderText = "Reason";
            Reason.MinimumWidth = 8;
            Reason.Name = "Reason";
            Reason.ReadOnly = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(30, 489);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 17;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnView
            // 
            btnView.Location = new Point(171, 489);
            btnView.Name = "btnView";
            btnView.Size = new Size(112, 34);
            btnView.TabIndex = 18;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(312, 489);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 19;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(30, 542);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 20;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(171, 542);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 21;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(312, 542);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 22;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(139, 591);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(202, 34);
            btnExit.TabIndex = 23;
            btnExit.Text = "Back To Main Menu";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // txtSearchAppointmentID
            // 
            txtSearchAppointmentID.Location = new Point(225, 126);
            txtSearchAppointmentID.Name = "txtSearchAppointmentID";
            txtSearchAppointmentID.Size = new Size(150, 31);
            txtSearchAppointmentID.TabIndex = 24;
            // 
            // lblSearchAppointmentID
            // 
            lblSearchAppointmentID.AutoSize = true;
            lblSearchAppointmentID.Location = new Point(12, 126);
            lblSearchAppointmentID.Name = "lblSearchAppointmentID";
            lblSearchAppointmentID.Size = new Size(198, 25);
            lblSearchAppointmentID.TabIndex = 25;
            lblSearchAppointmentID.Text = "Search Appointment ID";
            // 
            // AppointmentForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1297, 637);
            Controls.Add(lblSearchAppointmentID);
            Controls.Add(txtSearchAppointmentID);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnView);
            Controls.Add(btnAdd);
            Controls.Add(dvgAppointment);
            Controls.Add(txtReason);
            Controls.Add(lblReason);
            Controls.Add(cmbStatus);
            Controls.Add(lblStatus);
            Controls.Add(dtpAppointmentTime);
            Controls.Add(lblAppointmentTime);
            Controls.Add(dtpAppointmentDate);
            Controls.Add(lblAppointmentDate);
            Controls.Add(cmbDoctor);
            Controls.Add(lblDoctor);
            Controls.Add(cmbPatient);
            Controls.Add(lblPatient);
            Controls.Add(txtAppointmentID);
            Controls.Add(lblAppointmentID);
            Controls.Add(lblTitle);
            Name = "AppointmentForm";
            Text = "AppointmentForm";
            ((System.ComponentModel.ISupportInitialize)dvgAppointment).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblAppointmentID;
        private TextBox txtAppointmentID;
        private Label lblPatient;
        private ComboBox cmbPatient;
        private Label lblDoctor;
        private ComboBox cmbDoctor;
        private Label lblAppointmentDate;
        private DateTimePicker dtpAppointmentDate;
        private Label lblAppointmentTime;
        private DateTimePicker dtpAppointmentTime;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblReason;
        private TextBox txtReason;
        private DataGridView dvgAppointment;
        private DataGridViewTextBoxColumn AppointmentID;
        private DataGridViewTextBoxColumn PatientID;
        private DataGridViewTextBoxColumn DoctorID;
        private DataGridViewTextBoxColumn AppointmentDate;
        private DataGridViewTextBoxColumn AppointmentTime;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn Reason;
        private Button btnAdd;
        private Button btnView;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private Button btnExit;
        private TextBox txtSearchAppointmentID;
        private Label lblSearchAppointmentID;
    }
}