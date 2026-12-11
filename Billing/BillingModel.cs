using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Billing
{
    internal class BillingModel
    {
        private int billID;
        private int patientID;
        private int appointmentID;
        private DateTime billDate;
        private decimal totalAmount;
        private string paymentStatus;

        public BillingModel()
        {
        }

        public BillingModel(int billID, int patientID, int appointmentID,
            DateTime billDate, decimal totalAmount, string paymentStatus)
        {
            this.billID = billID;
            this.patientID = patientID;
            this.appointmentID = appointmentID;
            this.billDate = billDate;
            this.totalAmount = totalAmount;
            this.paymentStatus = paymentStatus;
        }

        public int GetBillID()
        {
            return billID;
        }

        public void SetBillID(int billID)
        {
            this.billID = billID;
        }

        public int GetPatientID()
        {
            return patientID;
        }

        public void SetPatientID(int patientID)
        {
            this.patientID = patientID;
        }

        public int GetAppointmentID()
        {
            return appointmentID;
        }

        public void SetAppointmentID(int appointmentID)
        {
            this.appointmentID = appointmentID;
        }

        public DateTime GetBillDate()
        {
            return billDate;
        }

        public void SetBillDate(DateTime billDate)
        {
            this.billDate = billDate;
        }

        public decimal GetTotalAmount()
        {
            return totalAmount;
        }

        public void SetTotalAmount(decimal totalAmount)
        {
            this.totalAmount = totalAmount;
        }

        public string GetPaymentStatus()
        {
            return paymentStatus;
        }

        public void SetPaymentStatus(string paymentStatus)
        {
            this.paymentStatus = paymentStatus;
        }

        public override string ToString()
        {
            return billID + " " + patientID + " " + appointmentID + " "
                + billDate + " " + totalAmount + " " + paymentStatus;
        }
    }
}
