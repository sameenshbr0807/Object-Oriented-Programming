namespace DesktopApplicationProject_OOP
{
    partial class BillingForm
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
            lblBillID = new Label();
            txtBillID = new TextBox();
            lblPatient = new Label();
            cmbPatient = new ComboBox();
            lblAppointment = new Label();
            cmbAppointment = new ComboBox();
            lblBillDate = new Label();
            dtpBillDate = new DateTimePicker();
            lblTotalAmount = new Label();
            txtTotalAmount = new TextBox();
            lblPaymentStatus = new Label();
            cmbPaymentStatus = new ComboBox();
            dgvBills = new DataGridView();
            BillID = new DataGridViewTextBoxColumn();
            PatientID = new DataGridViewTextBoxColumn();
            AppointmentID = new DataGridViewTextBoxColumn();
            BillDate = new DataGridViewTextBoxColumn();
            TotalAmount = new DataGridViewTextBoxColumn();
            PaymentStatus = new DataGridViewTextBoxColumn();
            btnGenerate = new Button();
            btnView = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            btnExit = new Button();
            lblSearchBillID = new Label();
            txtSearchBillID = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvBills).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(459, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(184, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "BILLING MENU";
            // 
            // lblBillID
            // 
            lblBillID.AutoSize = true;
            lblBillID.Location = new Point(12, 70);
            lblBillID.Name = "lblBillID";
            lblBillID.Size = new Size(57, 25);
            lblBillID.TabIndex = 1;
            lblBillID.Text = "Bill ID";
            // 
            // txtBillID
            // 
            txtBillID.Location = new Point(114, 67);
            txtBillID.Name = "txtBillID";
            txtBillID.ReadOnly = true;
            txtBillID.Size = new Size(150, 31);
            txtBillID.TabIndex = 2;
            // 
            // lblPatient
            // 
            lblPatient.AutoSize = true;
            lblPatient.Location = new Point(12, 174);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new Size(65, 25);
            lblPatient.TabIndex = 3;
            lblPatient.Text = "Patient";
            // 
            // cmbPatient
            // 
            cmbPatient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPatient.FormattingEnabled = true;
            cmbPatient.Location = new Point(148, 174);
            cmbPatient.Name = "cmbPatient";
            cmbPatient.Size = new Size(182, 33);
            cmbPatient.TabIndex = 4;
            // 
            // lblAppointment
            // 
            lblAppointment.AutoSize = true;
            lblAppointment.Location = new Point(8, 223);
            lblAppointment.Name = "lblAppointment";
            lblAppointment.Size = new Size(118, 25);
            lblAppointment.TabIndex = 5;
            lblAppointment.Text = "Appointment";
            // 
            // cmbAppointment
            // 
            cmbAppointment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAppointment.FormattingEnabled = true;
            cmbAppointment.Location = new Point(148, 223);
            cmbAppointment.Name = "cmbAppointment";
            cmbAppointment.Size = new Size(182, 33);
            cmbAppointment.TabIndex = 6;
            // 
            // lblBillDate
            // 
            lblBillDate.AutoSize = true;
            lblBillDate.Location = new Point(12, 267);
            lblBillDate.Name = "lblBillDate";
            lblBillDate.Size = new Size(76, 25);
            lblBillDate.TabIndex = 7;
            lblBillDate.Text = "Bill Date";
            // 
            // dtpBillDate
            // 
            dtpBillDate.Format = DateTimePickerFormat.Short;
            dtpBillDate.Location = new Point(157, 262);
            dtpBillDate.Name = "dtpBillDate";
            dtpBillDate.Size = new Size(169, 31);
            dtpBillDate.TabIndex = 8;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(12, 313);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(119, 25);
            lblTotalAmount.TabIndex = 9;
            lblTotalAmount.Text = "Total Amount";
            // 
            // txtTotalAmount
            // 
            txtTotalAmount.Location = new Point(163, 307);
            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.Size = new Size(150, 31);
            txtTotalAmount.TabIndex = 10;
            // 
            // lblPaymentStatus
            // 
            lblPaymentStatus.AutoSize = true;
            lblPaymentStatus.Location = new Point(12, 359);
            lblPaymentStatus.Name = "lblPaymentStatus";
            lblPaymentStatus.Size = new Size(133, 25);
            lblPaymentStatus.TabIndex = 11;
            lblPaymentStatus.Text = "Payment Status";
            // 
            // cmbPaymentStatus
            // 
            cmbPaymentStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentStatus.FormattingEnabled = true;
            cmbPaymentStatus.Location = new Point(163, 359);
            cmbPaymentStatus.Name = "cmbPaymentStatus";
            cmbPaymentStatus.Size = new Size(182, 33);
            cmbPaymentStatus.TabIndex = 12;
            // 
            // dgvBills
            // 
            dgvBills.AllowUserToAddRows = false;
            dgvBills.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBills.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBills.Columns.AddRange(new DataGridViewColumn[] { BillID, PatientID, AppointmentID, BillDate, TotalAmount, PaymentStatus });
            dgvBills.Location = new Point(377, 80);
            dgvBills.MultiSelect = false;
            dgvBills.Name = "dgvBills";
            dgvBills.ReadOnly = true;
            dgvBills.RowHeadersWidth = 62;
            dgvBills.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBills.Size = new Size(856, 366);
            dgvBills.TabIndex = 13;
            dgvBills.CellClick += dgvBills_CellClick;
            // 
            // BillID
            // 
            BillID.DataPropertyName = "BillID";
            BillID.HeaderText = "Bill ID";
            BillID.MinimumWidth = 8;
            BillID.Name = "BillID";
            BillID.ReadOnly = true;
            // 
            // PatientID
            // 
            PatientID.DataPropertyName = "PatientID";
            PatientID.HeaderText = "Patient ID";
            PatientID.MinimumWidth = 8;
            PatientID.Name = "PatientID";
            PatientID.ReadOnly = true;
            // 
            // AppointmentID
            // 
            AppointmentID.DataPropertyName = "AppointmentID";
            AppointmentID.HeaderText = "Appointment ID";
            AppointmentID.MinimumWidth = 8;
            AppointmentID.Name = "AppointmentID";
            AppointmentID.ReadOnly = true;
            // 
            // BillDate
            // 
            BillDate.DataPropertyName = "BillDate";
            BillDate.HeaderText = "Bill Date";
            BillDate.MinimumWidth = 8;
            BillDate.Name = "BillDate";
            BillDate.ReadOnly = true;
            // 
            // TotalAmount
            // 
            TotalAmount.DataPropertyName = "TotalAmount";
            TotalAmount.HeaderText = "Total Amount";
            TotalAmount.MinimumWidth = 8;
            TotalAmount.Name = "TotalAmount";
            TotalAmount.ReadOnly = true;
            // 
            // PaymentStatus
            // 
            PaymentStatus.DataPropertyName = "PaymentStatus";
            PaymentStatus.HeaderText = "Payment Status";
            PaymentStatus.MinimumWidth = 8;
            PaymentStatus.Name = "PaymentStatus";
            PaymentStatus.ReadOnly = true;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(27, 443);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(132, 34);
            btnGenerate.TabIndex = 14;
            btnGenerate.Text = "Generate Bill";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnView
            // 
            btnView.Location = new Point(182, 443);
            btnView.Name = "btnView";
            btnView.Size = new Size(112, 34);
            btnView.TabIndex = 15;
            btnView.Text = "View Bills";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(30, 489);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(129, 34);
            btnUpdate.TabIndex = 16;
            btnUpdate.Text = "Update Bills";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(179, 487);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 17;
            btnDelete.Text = "Delete Bills";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(34, 542);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 18;
            btnSearch.Text = "Search Bills";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(182, 542);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 19;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(72, 597);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(181, 34);
            btnExit.TabIndex = 20;
            btnExit.Text = "Back To Main Menu";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblSearchBillID
            // 
            lblSearchBillID.AutoSize = true;
            lblSearchBillID.Location = new Point(12, 122);
            lblSearchBillID.Name = "lblSearchBillID";
            lblSearchBillID.Size = new Size(114, 25);
            lblSearchBillID.TabIndex = 21;
            lblSearchBillID.Text = "Search Bill ID";
            // 
            // txtSearchBillID
            // 
            txtSearchBillID.Location = new Point(144, 120);
            txtSearchBillID.Name = "txtSearchBillID";
            txtSearchBillID.Size = new Size(150, 31);
            txtSearchBillID.TabIndex = 22;
            // 
            // BillingForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1261, 679);
            Controls.Add(txtSearchBillID);
            Controls.Add(lblSearchBillID);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnView);
            Controls.Add(btnGenerate);
            Controls.Add(dgvBills);
            Controls.Add(cmbPaymentStatus);
            Controls.Add(lblPaymentStatus);
            Controls.Add(txtTotalAmount);
            Controls.Add(lblTotalAmount);
            Controls.Add(dtpBillDate);
            Controls.Add(lblBillDate);
            Controls.Add(cmbAppointment);
            Controls.Add(lblAppointment);
            Controls.Add(cmbPatient);
            Controls.Add(lblPatient);
            Controls.Add(txtBillID);
            Controls.Add(lblBillID);
            Controls.Add(lblTitle);
            Name = "BillingForm";
            Text = "BillingForm";
            ((System.ComponentModel.ISupportInitialize)dgvBills).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblBillID;
        private TextBox txtBillID;
        private Label lblPatient;
        private ComboBox cmbPatient;
        private Label lblAppointment;
        private ComboBox cmbAppointment;
        private Label lblBillDate;
        private DateTimePicker dtpBillDate;
        private Label lblTotalAmount;
        private TextBox txtTotalAmount;
        private Label lblPaymentStatus;
        private ComboBox cmbPaymentStatus;
        private DataGridView dgvBills;
        private DataGridViewTextBoxColumn BillID;
        private DataGridViewTextBoxColumn PatientID;
        private DataGridViewTextBoxColumn AppointmentID;
        private DataGridViewTextBoxColumn BillDate;
        private DataGridViewTextBoxColumn TotalAmount;
        private DataGridViewTextBoxColumn PaymentStatus;
        private Button btnGenerate;
        private Button btnView;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private Button btnExit;
        private Label lblSearchBillID;
        private TextBox txtSearchBillID;
    }
}