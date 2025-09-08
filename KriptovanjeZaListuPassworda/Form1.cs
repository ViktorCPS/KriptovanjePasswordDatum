using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KriptovanjeZaListuPassworda
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string connString = ConfigurationManager.AppSettings["connString"];
        Dictionary<string,string> users= new Dictionary<string,string>();
        Dictionary<string,string> usersCrypted= new Dictionary<string,string>();
        private void Form1_Load(object sender, EventArgs e)
        {
            btnIzveziExcel.Visible=false;
        }

        private void btnConnectDB_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDB.Text != "" && txtSqlServer.Text != "" && txtPassword.Text != "" && txtUser.Text != "")
                {
                    connString = "Data Source="+txtSqlServer.Text+";Initial Catalog="+txtDB.Text+";User ID="+txtUser.Text+";Password="+txtPassword.Text+";MultipleActiveResultSets=True";
                    IzvlacenjeFja();
                }
                else if (connString != null && connString != "")
                {
                    IzvlacenjeFja();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnIzveziExcel_Click(object sender, EventArgs e)
        {
            foreach (KeyValuePair<string,string> pair in users)
            {
                string cryptedPass=EncryptPassword(pair.Value);
                usersCrypted.Add(pair.Key, cryptedPass);
            }

            if (usersCrypted.Count > 0)
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                    sfd.Title = "Save Excel File";
                    sfd.FileName = "Kriptovani passwordi za korisnike.xlsx"; // default name

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        // Create Excel file
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Data");

                            // Headers
                            worksheet.Cell(1, 1).Value = "Key";
                            worksheet.Cell(1, 2).Value = "Value";

                            // Fill data
                            int row = 2;
                            foreach (var kvp in usersCrypted)
                            {
                                worksheet.Cell(row, 1).Value = kvp.Key;
                                worksheet.Cell(row, 2).Value = kvp.Value;
                                worksheet.Cell(row, 3).Value = "UPDATE actamgr.appl_users SET password='" + kvp.Value + "' WHERE user_id='" + kvp.Key + "'";
                                row++;
                            }

                            // Save to chosen path
                            workbook.SaveAs(sfd.FileName);
                        }

                        MessageBox.Show("Export completed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                    //using (var workbook = new XLWorkbook())
                    //{
                    //    var worksheet = workbook.Worksheets.Add("Data");

                    //    // Headers
                    //    worksheet.Cell(1, 1).Value = "user_id";
                    //    worksheet.Cell(1, 2).Value = "password";

                    //    // Fill data
                    //    int row = 2;
                    //    foreach (var kvp in usersCrypted)
                    //    {
                    //        worksheet.Cell(row, 1).Value = kvp.Key;
                    //        worksheet.Cell(row, 2).Value = kvp.Value;
                    //        worksheet.Cell(row, 3).Value = "UPDATE actamgr.appl_users SET password='"+kvp.Value+"' WHERE user_id='"+kvp.Key+"'";
                    //        row++;
                    //    }

                    //    // Save file
                    //    workbook.SaveAs("Kriptovani passwordi za korisnike.xlsx");
                    //}
                }
        }
        readonly string hash = "1icenc@";
        public string EncryptPassword(string textPassword)
        {
            string dateString = textPassword;
            byte[] data = UTF8Encoding.UTF8.GetBytes(dateString);
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
            {
                byte[] keys = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(hash));
                using (TripleDESCryptoServiceProvider tripDes = new TripleDESCryptoServiceProvider() { Key = keys, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 })
                {
                    ICryptoTransform transform = tripDes.CreateEncryptor();
                    byte[] res = transform.TransformFinalBlock(data, 0, data.Length);
                    string result = Convert.ToBase64String(res, 0, res.Length);
                    return result;
                }
            }
        }
        public void IzvlacenjeFja()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT user_id,password FROM actamgr.appl_users";
                users.Clear();
                usersCrypted.Clear();

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string userId = reader.GetString(0);
                            string password = reader.GetString(1);
                            users.Add(userId, password);
                            dgwUsers.Rows.Add(userId, password);
                        }
                    }
                }
                conn.Close();
            }
            if (users.Count > 0)
            {
                btnIzveziExcel.Visible = true;
            }
        }
    }
}
