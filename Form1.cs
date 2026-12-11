namespace DesktopApplicationProject_OOP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            PatientForm patientform = new PatientForm();
            patientform.Show();

        }

        private void btnDoctor_Click(object sender, EventArgs e)
        {
            DoctorForm doctorform = new DoctorForm();
            doctorform.Show();
        }

        private void btnAppointment_Click(object sender, EventArgs e)
        {
            AppointmentForm appointmentform = new AppointmentForm();
            appointmentform.Show();
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            BillingForm billingform = new BillingForm();
            billingform.Show();
        }
    }
}
