using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Appointment
{
    internal class AppointmentRepoDB : AppointmentRepo
    {
        private readonly string _connectionString =@"Data Source=.\SQLEXPRESS;Initial Catalog=HospitalManagementDB;Integrated Security=True;TrustServerCertificate=True;";
        public void AddAppointment(AppointmentModel appointment)
        {
            using (SqlConnection con =new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Appointment
                (PatientID, DoctorID, AppointmentDate,
                AppointmentTime, Status, Reason)
                VALUES
                (@PatientID, @DoctorID, @Date,
                @Time, @Status, @Reason)";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PatientID",
                        appointment.GetPatientID());

                    cmd.Parameters.AddWithValue("@DoctorID",
                        appointment.GetDoctorID());

                    cmd.Parameters.AddWithValue("@Date",
                        appointment.GetAppointmentDate());

                    cmd.Parameters.AddWithValue("@Time",
                        appointment.GetAppointmentTime());

                    cmd.Parameters.AddWithValue("@Status",
                        appointment.GetStatus());

                    cmd.Parameters.AddWithValue("@Reason",
                        appointment.GetReason());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void UpdateAppointment(AppointmentModel appointment)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Appointment SET
                PatientID=@PatientID,
                DoctorID=@DoctorID,
                AppointmentDate=@Date,
                AppointmentTime=@Time,
                Status=@Status,
                Reason=@Reason
                WHERE AppointmentID=@ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID",
                        appointment.GetAppointmentID());

                    cmd.Parameters.AddWithValue("@PatientID",
                        appointment.GetPatientID());

                    cmd.Parameters.AddWithValue("@DoctorID",
                        appointment.GetDoctorID());

                    cmd.Parameters.AddWithValue("@Date",
                        appointment.GetAppointmentDate());

                    cmd.Parameters.AddWithValue("@Time",
                        appointment.GetAppointmentTime());

                    cmd.Parameters.AddWithValue("@Status",
                        appointment.GetStatus());

                    cmd.Parameters.AddWithValue("@Reason",
                        appointment.GetReason());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void DeleteAppointment(AppointmentModel appointment)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Appointment WHERE AppointmentID=@ID";

                using (SqlCommand cmd =new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", appointment.GetAppointmentID());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public AppointmentModel GetAppointmentById(int appointmentID)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Appointment WHERE AppointmentID=@ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", appointmentID);

                    con.Open();

                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            AppointmentModel appointment =
                                new AppointmentModel(
                                    Convert.ToInt32(reader["AppointmentID"]),
                                    Convert.ToInt32(reader["PatientID"]),
                                    Convert.ToInt32(reader["DoctorID"]),
                                    Convert.ToDateTime(reader["AppointmentDate"]),
                                    TimeSpan.Parse(reader["AppointmentTime"].ToString()),
                                    reader["Status"].ToString(),
                                    reader["Reason"].ToString()
                                );

                            return appointment;
                        }
                    }
                }
            }

            return null;
        }
        public List<AppointmentModel> GetAllAppointments()
        {
            List<AppointmentModel> appointments =new List<AppointmentModel>();

            using (SqlConnection con =new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Appointment";

                using (SqlCommand cmd =new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            AppointmentModel appointment = new AppointmentModel(
                                    Convert.ToInt32(reader["AppointmentID"]),
                                    Convert.ToInt32(reader["PatientID"]),
                                    Convert.ToInt32(reader["DoctorID"]),
                                    Convert.ToDateTime(reader["AppointmentDate"]),
                                    TimeSpan.Parse(reader["AppointmentTime"].ToString()),
                                    reader["Status"].ToString(),
                                    reader["Reason"].ToString()
                                );

                            appointments.Add(appointment);
                        }
                    }
                }
            }

            return appointments;
        }
    }
}
