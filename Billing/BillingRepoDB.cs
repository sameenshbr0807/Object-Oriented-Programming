using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Billing
{
        internal class BillingRepoDB : BillingRepo
        {
            string _connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=HospitalManagementDB;Integrated Security=True;TrustServerCertificate=True;";

            public void AddBill(BillingModel bill)
            {
                string query = "INSERT INTO Billing (PatientID, AppointmentID, BillDate, TotalAmount, PaymentStatus) VALUES (@PatientID, @AppointmentID, @BillDate, @TotalAmount, @PaymentStatus)";

                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PatientID", bill.GetPatientID());
                        cmd.Parameters.AddWithValue("@AppointmentID", bill.GetAppointmentID());
                        cmd.Parameters.AddWithValue("@BillDate", bill.GetBillDate());
                        cmd.Parameters.AddWithValue("@TotalAmount", bill.GetTotalAmount());
                        cmd.Parameters.AddWithValue("@PaymentStatus", bill.GetPaymentStatus());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            public void UpdateBill(BillingModel bill)
            {
                string query = "UPDATE Billing SET PatientID=@PatientID, AppointmentID=@AppointmentID, BillDate=@BillDate, TotalAmount=@TotalAmount, PaymentStatus=@PaymentStatus WHERE BillID=@BillID";

                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@BillID", bill.GetBillID());
                        cmd.Parameters.AddWithValue("@PatientID", bill.GetPatientID());
                        cmd.Parameters.AddWithValue("@AppointmentID", bill.GetAppointmentID());
                        cmd.Parameters.AddWithValue("@BillDate", bill.GetBillDate());
                        cmd.Parameters.AddWithValue("@TotalAmount", bill.GetTotalAmount());
                        cmd.Parameters.AddWithValue("@PaymentStatus", bill.GetPaymentStatus());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            public void DeleteBill(BillingModel bill)
            {
                string query = "DELETE FROM Billing WHERE BillID=@BillID";

                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@BillID", bill.GetBillID());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            public BillingModel GetBillById(int billID)
            {
                string query = "SELECT * FROM Billing WHERE BillID=@BillID";

                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@BillID", billID);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                BillingModel bill = new BillingModel();

                                bill.SetBillID(Convert.ToInt32(reader["BillID"]));
                                bill.SetPatientID(Convert.ToInt32(reader["PatientID"]));
                                bill.SetAppointmentID(Convert.ToInt32(reader["AppointmentID"]));
                                bill.SetBillDate(Convert.ToDateTime(reader["BillDate"]));
                                bill.SetTotalAmount(Convert.ToDecimal(reader["TotalAmount"]));
                                bill.SetPaymentStatus(reader["PaymentStatus"].ToString());

                                return bill;
                            }
                        }
                    }
                }

            return null;
            }

            public List<BillingModel> GetAllBills()
            {
                List<BillingModel> bills = new List<BillingModel>();

                string query = "SELECT * FROM Billing";

                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                BillingModel bill = new BillingModel();

                                bill.SetBillID(Convert.ToInt32(reader["BillID"]));
                                bill.SetPatientID(Convert.ToInt32(reader["PatientID"]));
                                bill.SetAppointmentID(Convert.ToInt32(reader["AppointmentID"]));
                                bill.SetBillDate(Convert.ToDateTime(reader["BillDate"]));
                                bill.SetTotalAmount(Convert.ToDecimal(reader["TotalAmount"]));
                                bill.SetPaymentStatus(reader["PaymentStatus"].ToString());

                                bills.Add(bill);
                            }
                        }
                    }
                }

                return bills;
            }
        }
    }
