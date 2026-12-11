using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Appointment
{
    internal class AppointmentModel
    {
            private int appointmentID;
            private int patientID;
            private int doctorID;
            private DateTime appointmentDate;
            private TimeSpan appointmentTime;
            private string status;
            private string reason;
            public AppointmentModel()
            {
            }
            public AppointmentModel(int appointmentID, int patientID,
                int doctorID, DateTime appointmentDate,
                TimeSpan appointmentTime, string status, string reason)
            {
                this.appointmentID = appointmentID;
                this.patientID = patientID;
                this.doctorID = doctorID;
                this.appointmentDate = appointmentDate;
                this.appointmentTime = appointmentTime;
                this.status = status;
                this.reason = reason;
            }
            public void SetAppointmentID(int appointmentID)
            {
                this.appointmentID = appointmentID;
            }

            public int GetAppointmentID()
            {
                return appointmentID;
            }
            public void SetPatientID(int patientID)
            {
                this.patientID = patientID;
            }

            public int GetPatientID()
            {
                return patientID;
            }
            public void SetDoctorID(int doctorID)
            {
                this.doctorID = doctorID;
            }

            public int GetDoctorID()
            {
                return doctorID;
            }
            public void SetAppointmentDate(DateTime appointmentDate)
            {
                this.appointmentDate = appointmentDate;
            }

            public DateTime GetAppointmentDate()
            {
                return appointmentDate;
            }
            public void SetAppointmentTime(TimeSpan appointmentTime)
            {
                this.appointmentTime = appointmentTime;
            }

            public TimeSpan GetAppointmentTime()
            {
                return appointmentTime;
            }
            public void SetStatus(string status)
            {
                this.status = status;
            }

        public string GetStatus()
        {
            return status;
        }
            public void SetReason(string reason)
            {
                this.reason = reason;
            }

            public string GetReason()
            {
                return reason;
            }
            public override string ToString()
            {
                return "Appointment ID: " + appointmentID +
                       "\nPatient ID: " + patientID +
                       "\nDoctor ID: " + doctorID +
                       "\nAppointment Date: " + appointmentDate +
                       "\nAppointment Time: " + appointmentTime +
                       "\nStatus: " + status +
                       "\nReason: " + reason;
            }
        }
    }
