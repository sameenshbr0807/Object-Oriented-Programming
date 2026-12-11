using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Doctor
{
    internal class DoctorRepoDB : DoctorRepo
    {
            private readonly string _connectionString =@"Data Source=.\SQLEXPRESS;Initial Catalog=HospitalManagementDB;Integrated Security=True;TrustServerCertificate=True;";
            public void AddDoctor(DoctorModel doctor)
            {
                using (SqlConnection con =
                    new SqlConnection(_connectionString))
                {
                    string query = @"INSERT INTO Doctor
                (DoctorName, Specialization, Phone, Gender, ConsultationFee)
                VALUES
                (@Name, @Specialization, @Phone, @Gender, @Fee)";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name",
                            doctor.GetDoctorName());

                        cmd.Parameters.AddWithValue("@Specialization",
                            doctor.GetSpecialization());

                        cmd.Parameters.AddWithValue("@Phone",
                            doctor.GetPhone());

                        cmd.Parameters.AddWithValue("@Gender",
                            doctor.GetGender());

                        cmd.Parameters.AddWithValue("@Fee",
                            doctor.GetConsultationFee());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            public void UpdateDoctor(DoctorModel doctor)
            {
                using (SqlConnection con =new SqlConnection(_connectionString))
                {
                    string query = @"UPDATE Doctor SET
                DoctorName=@Name,
                Specialization=@Specialization,
                Phone=@Phone,
                Gender=@Gender,
                ConsultationFee=@Fee
                WHERE DoctorID=@ID";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID",
                            doctor.GetDoctorID());

                        cmd.Parameters.AddWithValue("@Name",
                            doctor.GetDoctorName());

                        cmd.Parameters.AddWithValue("@Specialization",
                            doctor.GetSpecialization());

                        cmd.Parameters.AddWithValue("@Phone",
                            doctor.GetPhone());

                        cmd.Parameters.AddWithValue("@Gender",
                            doctor.GetGender());

                        cmd.Parameters.AddWithValue("@Fee",
                            doctor.GetConsultationFee());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            public void DeleteDoctor(DoctorModel doctor)
            {
                using (SqlConnection con =new SqlConnection(_connectionString))
                {
                    string query =
                        "DELETE FROM Doctor WHERE DoctorID=@ID";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID",
                            doctor.GetDoctorID());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            public DoctorModel GetDoctorById(int doctorID)
            {
                using (SqlConnection con =
                    new SqlConnection(_connectionString))
                {
                    string query =
                        "SELECT * FROM Doctor WHERE DoctorID=@ID";

                    using (SqlCommand cmd =new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", doctorID);

                        con.Open();

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                DoctorModel doctor = new DoctorModel(
                                    Convert.ToInt32(reader["DoctorID"]),
                                    reader["DoctorName"].ToString(),
                                    reader["Specialization"].ToString(),
                                    reader["Phone"].ToString(),
                                    reader["Gender"].ToString(),
                                    Convert.ToDecimal(reader["ConsultationFee"])
                                );

                                return doctor;
                            }
                        }
                    }
                }

            return null;
            }
            public List<DoctorModel> GetAllDoctors()
            {
                List<DoctorModel> doctors = new List<DoctorModel>();

                using (SqlConnection con =new SqlConnection(_connectionString))
                {
                    string query = "SELECT * FROM Doctor";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();

                        using (SqlDataReader reader =cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DoctorModel doctor =
                                    new DoctorModel(
                                        Convert.ToInt32(reader["DoctorID"]),
                                        reader["DoctorName"].ToString(),
                                        reader["Specialization"].ToString(),
                                        reader["Phone"].ToString(),
                                        reader["Gender"].ToString(),
                                        Convert.ToDecimal(reader["ConsultationFee"])
                                    );

                                doctors.Add(doctor);
                            }
                        }
                    }
                }

                return doctors;
            }
        }
    }
