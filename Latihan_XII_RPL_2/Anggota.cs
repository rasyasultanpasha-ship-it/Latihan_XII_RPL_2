using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Latihan_XII_RPL_2
{
    public partial class Anggota : Form
    {
        private readonly string koneksiString = "server=localhost;database=dbperpustakaan;uid=root;pwd=;";

        public Anggota()
        {
            InitializeComponent();
        }

        private void Anggota_Load(object sender, EventArgs e)
        {
            // Atur format DateTimePicker
            //dtTanggalLahir.Format = DateTimePickerFormat.Custom;
            //dtTanggalLahir.CustomFormat = "yyyy-MM-dd";

            // Tampilkan data saat form pertama kali dibuka
            TampilData();
        }
        private void refreshData()
        {

            MySqlConnection conn = new MySqlConnection("server=localhost;database=dbperpustakaan;uid=root;pwd=;");
            try
            {
                conn.Open();
                string query = "SELECT * FROM Anggota";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvAnggota.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mysql Error dengan info : " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void TampilData()
        {
            try
            {
                using (MySqlConnection koneksi = new MySqlConnection(koneksiString))
                {
                    koneksi.Open();
                    string query = "SELECT * FROM anggota";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, koneksi);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvAnggota.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saat menampilkan data: " + ex.Message);
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string jk = rdbLakilaki.Checked ? "Laki-laki" : "Perempuan";

            try
            {
                using (MySqlConnection koneksi = new MySqlConnection(koneksiString))
                {
                    koneksi.Open();
                    string query = @"INSERT INTO anggota 
                                    (id_anggota, nama, alamat, jenis_kelamin, tanggal_lahir, telepon, jurusan) 
                                     VALUES (@id, @nama, @alamat, @jk, @tgl, @telepon, @jurusan)";

                    using (MySqlCommand cmd = new MySqlCommand(query, koneksi))
                    {
                        cmd.Parameters.AddWithValue("@id", txtId.Text);
                        cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                        cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text);
                        cmd.Parameters.AddWithValue("@jk", jk);
                        // kirim langsung DateTime, jangan ToString
                        cmd.Parameters.AddWithValue("@tgl", dtTanggalLahir.Text);
                        cmd.Parameters.AddWithValue("@telepon", txtTelepon.Text);
                        cmd.Parameters.AddWithValue("@jurusan", cmbJurusan.Text);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Data berhasil disimpan!", "Informasi");
                    TampilData(); // refresh DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saat menyimpan data: " + ex.Message);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvAnggota.SelectedRows.Count > 0)
            {
                string id = dgvAnggota.SelectedRows[0].Cells["id_anggota"].Value.ToString();

                try
                {
                    using (MySqlConnection koneksi = new MySqlConnection(koneksiString))
                    {
                        koneksi.Open();
                        string query = "DELETE FROM anggota WHERE id_anggota=@id";

                        using (MySqlCommand cmd = new MySqlCommand(query, koneksi))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Data berhasil dihapus!", "Informasi");
                        TampilData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saat menghapus data: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Pilih data yang ingin dihapus terlebih dahulu!");
            }
        }
    }
}
