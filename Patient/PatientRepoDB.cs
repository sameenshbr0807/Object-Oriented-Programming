using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DesktopAppProject1.Patient
{
    internal class PatientRepoDB : PatientRepo
    {
            private readonly string _connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=HospitalManagementDB;Integrated Security=True;TrustServerCertificate=True;";
            public void AddPatient(PatientModel patient)
            {
                using (SqlConnection con =
                    new SqlConnection(_connectionString))
                {
                    string query = @"INSERT INTO Patient
                (PatientName, Age, Gender, Phone, Address)
                VALUES
                (@Name, @Age, @Gender, @Phone, @Address)";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name",
                            patient.GetPatientName());

                        cmd.Parameters.AddWithValue("@Age",
                            patient.GetAge());

                        cmd.Parameters.AddWithValue("@Gender",
                            patient.GetGender());

                        cmd.Parameters.AddWithValue("@Phone",
                            patient.GetPhone());

                        cmd.Parameters.AddWithValue("@Address",
                            patient.GetAddress());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            public void UpdatePatient(PatientModel patient)
            {
                using (SqlConnection con =new SqlConnection(_connectionString))
                {
                    string query = @"UPDATE Patient SET
                PatientName=@Name,
                Age=@Age,
                Gender=@Gender,
                Phone=@Phone,
                Address=@Address
                WHERE PatientID=@ID";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID",
                            patient.GetPatientID());

                        cmd.Parameters.AddWithValue("@Name",
                            patient.GetPatientName());

                        cmd.Parameters.AddWithValue("@Age",
                            patient.GetAge());

                        cmd.Parameters.AddWithValue("@Gender",
                            patient.GetGender());

                        cmd.Parameters.AddWithValue("@Phone",
                            patient.GetPhone());

                        cmd.Parameters.AddWithValue("@Address",
                            patient.GetAddress());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            public void DeletePatient(PatientModel patient)
            {
                using (SqlConnection con =new SqlConnection(_connectionString))
                {
                    string query =
                        "DELETE FROM Patient WHERE PatientID=@ID";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID",
                            patient.GetPatientID());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            public PatientModel GetPatientById(int patientID)
            {
                using (SqlConnection con =  new SqlConnection(_connectionString))
                {
                    string query =
                        "SELECT * FROM Patient WHERE PatientID=@ID";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", patientID);

                        con.Open();

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                            int age = 0;

                            if (reader["Age"] != DBNull.Value)
                            {
                                age = Convert.ToInt32(reader["Age"]);
                            }
                            PatientModel patient = new PatientModel(
                                    Convert.ToInt32(reader["PatientID"]),
                                    reader["PatientName"].ToString(),
                                    age,
                                    reader["Gender"].ToString(),
                                    reader["Phone"].ToString(),
                                    reader["Address"].ToString()
                                );

                                return patient;
                            }
                        }
                    }
                }

            return null;
            }
            public List<PatientModel> GetAllPatients()
            {
                List<PatientModel> patients =
                    new List<PatientModel>();

                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = "SELECT * FROM Patient";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        con.Open();

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                            int age = 0;

                            if (reader["Age"] != DBNull.Value)
                            {
                                age = Convert.ToInt32(reader["Age"]);
                            }
                            PatientModel patient = new PatientModel(
                                        Convert.ToInt32(reader["PatientID"]),
                                        reader["PatientName"].ToString(),
                                        age,
                                        reader["Gender"].ToString(),
                                        reader["Phone"].ToString(),
                                        reader["Address"].ToString()
                                    );

                                patients.Add(patient);
                            }
                        }
                    }
                }

                return patients;
            }
        }
    }
