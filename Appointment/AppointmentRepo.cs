using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Appointment
{
    internal interface AppointmentRepo
    {
        void AddAppointment(AppointmentModel appointment);
        void UpdateAppointment(AppointmentModel appointment);
        void DeleteAppointment(AppointmentModel Appointment);
        AppointmentModel GetAppointmentById(int appointmentID);
        List<AppointmentModel> GetAllAppointments();
    }
}
