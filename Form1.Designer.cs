namespace DesktopApplicationProject_OOP
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblHeading = new Label();
            btnPatient = new Button();
            btnDoctor = new Button();
            btnAppointment = new Button();
            btnBilling = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.Location = new Point(152, 18);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(476, 38);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "HOSPITAL MANAGEMENT SYSTEM";
            lblHeading.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnPatient
            // 
            btnPatient.Location = new Point(300, 131);
            btnPatient.Name = "btnPatient";
            btnPatient.Size = new Size(112, 34);
            btnPatient.TabIndex = 1;
            btnPatient.Text = "Patient";
            btnPatient.UseVisualStyleBackColor = true;
            btnPatient.Click += btnPatient_Click;
            // 
            // btnDoctor
            // 
            btnDoctor.Location = new Point(300, 171);
            btnDoctor.Name = "btnDoctor";
            btnDoctor.Size = new Size(112, 34);
            btnDoctor.TabIndex = 2;
            btnDoctor.Text = "Doctor";
            btnDoctor.UseVisualStyleBackColor = true;
            btnDoctor.Click += btnDoctor_Click;
            // 
            // btnAppointment
            // 
            btnAppointment.Location = new Point(300, 211);
            btnAppointment.Name = "btnAppointment";
            btnAppointment.Size = new Size(127, 34);
            btnAppointment.TabIndex = 3;
            btnAppointment.Text = "Appointment";
            btnAppointment.UseVisualStyleBackColor = true;
            btnAppointment.Click += btnAppointment_Click;
            // 
            // btnBilling
            // 
            btnBilling.Location = new Point(300, 251);
            btnBilling.Name = "btnBilling";
            btnBilling.Size = new Size(112, 34);
            btnBilling.TabIndex = 4;
            btnBilling.Text = "Billing";
            btnBilling.UseVisualStyleBackColor = true;
            btnBilling.Click += btnBilling_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(300, 291);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(112, 34);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnBilling);
            Controls.Add(btnAppointment);
            Controls.Add(btnDoctor);
            Controls.Add(btnPatient);
            Controls.Add(lblHeading);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Button btnPatient;
        private Button btnDoctor;
        private Button btnAppointment;
        private Button btnBilling;
        private Button btnExit;
    }
}
