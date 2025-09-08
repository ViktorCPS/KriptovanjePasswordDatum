using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace KriptovanjePrekoAES
{
    public partial class Form1 : Form
    {
        readonly string hash = "1icenc@";
        public Form1()
        {
            InitializeComponent();
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void lblRezultat_Click(object sender, EventArgs e)
        {
            if (txtRezultatKriptovanja.Text!="")
            {
                txtRezultatKriptovanja.SelectAll();
                txtRezultatKriptovanja.Focus();
                Clipboard.SetText(txtRezultatKriptovanja.Text); 
            }
        }
        private void dtpDatum_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                DateTime datumZaKriptovanje = dtpDatum.Value.Date;
                string rezultat = EncryptTime(datumZaKriptovanje);
                txtRezultatKriptovanja.Text = rezultat;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void btnDekript_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtKriptovanDatum.Text != "")
                {
                    DateTime dekriptovanDatum = DectryptTime(txtKriptovanDatum.Text);
                    txtRezultatDekriptovanja.Text = dekriptovanDatum.ToString("dd.MM.yyyy. HH:mm:ss");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public DateTime DectryptTime(string textDatum)
        {
            byte[] data = Convert.FromBase64String(textDatum);
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
            {
                byte[] keys = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(hash));
                using (TripleDESCryptoServiceProvider tripDes = new TripleDESCryptoServiceProvider() { Key = keys, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 })
                {
                    ICryptoTransform transform = tripDes.CreateDecryptor();
                    byte[] res = transform.TransformFinalBlock(data, 0, data.Length);
                    string result = UTF8Encoding.UTF8.GetString(res);
                    //DateTime dateTime = DateTime.ParseExact(result, "MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    DateTime dateTime=DateTime.Parse(result);
                    return dateTime;
                }
            }
        }
        public string DecryptPassword(string textPassword)
        {
            byte[] data = Convert.FromBase64String(textPassword);
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
            {
                byte[] keys = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(hash));
                using (TripleDESCryptoServiceProvider tripDes = new TripleDESCryptoServiceProvider() { Key = keys, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 })
                {
                    ICryptoTransform transform = tripDes.CreateDecryptor();
                    byte[] res = transform.TransformFinalBlock(data, 0, data.Length);
                    string result = UTF8Encoding.UTF8.GetString(res);
                    return result;
                }
            }
        }
        public string EncryptTime(DateTime date)
        {
            string dateString = date.ToString("MM/dd/yyyy HH:mm:ss");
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
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                dtpDatum.CustomFormat = "dd.MM.yyyy.";
                lblDatumCopy.Visible = false;
                lblPasswordCopy.Visible = false;
                lblKriptPasswordCopy.Visible = false;
                if (dtpDatum.Value != null)
                {
                    DateTime datumZaKriptovanje = dtpDatum.Value.Date;
                    string rezultat = EncryptTime(datumZaKriptovanje);
                    txtRezultatKriptovanja.Text = rezultat;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void btnDekriptujPassword_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtKriptovanPassword.Text != "")
                {
                    string password=DecryptPassword(txtKriptovanPassword.Text);
                    txtDekirptovanPassword.Text = password;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void btnKriptujPassword_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtPassword.Text != "")
                {
                    string kriptovanPassword=EncryptPassword(txtPassword.Text);
                    txtRezultatPassword.Text = kriptovanPassword;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void label4_Click(object sender, EventArgs e)
        {
            if (txtRezultatPassword.Text!="")
            {
                txtRezultatPassword.SelectAll();
                txtRezultatPassword.Focus();
                Clipboard.SetText(txtRezultatPassword.Text); 
            }
        }
        private void lblRezultatDekriptovanja_Click(object sender, EventArgs e)
        {
            if (txtRezultatDekriptovanja.Text!="")
            {
                txtRezultatDekriptovanja.SelectAll();
                txtRezultatDekriptovanja.Focus();
                Clipboard.SetText(txtRezultatDekriptovanja.Text); 
            }
        }
        private void lblRezultatPassword_Click(object sender, EventArgs e)
        {
            if (txtDekirptovanPassword.Text!="")
            {
                txtDekirptovanPassword.SelectAll();
                txtDekirptovanPassword.Focus();
                Clipboard.SetText(txtDekirptovanPassword.Text); 
            }
        }
    }
}
