using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Appointment
{
    internal class AppointmentService
    {
        AppointmentRepoDB repo = new AppointmentRepoDB();
        public void AddAppointment(AppointmentModel appointment)
        {
            repo.AddAppointment(appointment);
        }
        public void UpdateAppointment(AppointmentModel appointment)
        {
            repo.UpdateAppointment(appointment);
        }
        public void DeleteAppointment(AppointmentModel appointment)
        {
            repo.DeleteAppointment(appointment);
        }
        public AppointmentModel GetAppointmentById(int appointmentID)
        {
            return repo.GetAppointmentById(appointmentID);
        }
        public List<AppointmentModel> GetAllAppointments()
        {
            return repo.GetAllAppointments();
        }
    }
}
