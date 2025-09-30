using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Latihan_XII_RPL_2
{
    public partial class Peminjaman : Form
    {
        private readonly string koneksiString = "server=localhost;database=dbperpustakaan;uid=root;pwd=;";
        public Peminjaman()
        {
            InitializeComponent();
        }
        private void Peminjaman_Load(object sender, EventArgs e)
        {
            // saat form dibuka, isi comboBox
            //LoadComboBoxBuku();
            //LoadComboBoxAnggota();

            //// langsung tampilkan data peminjaman di DataGridView
            //TampilData();
        }

        private void LoadComboBoxBuku()
        {
            using (MySqlConnection conn = new MySqlConnection(koneksiString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id_Buku, Judul FROM buku"; 
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbBuku.DataSource = dt;
                    cmbBuku.DisplayMember = "Judul";   // tampil Judul buku
                    cmbBuku.ValueMember = "id_Buku";   // ambil ID
                    cmbBuku.SelectedIndex = -1;        // biar awalnya kosong
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Mysql Error Buku: " + ex.Message);
                }
            }
        }

        private void LoadComboBoxAnggota()
        {
            using (MySqlConnection conn = new MySqlConnection(koneksiString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id_anggota, nama FROM anggota";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbAnggota.DataSource = dt;
                    cmbAnggota.DisplayMember = "nama";     // tampil nama anggota
                    cmbAnggota.ValueMember = "id_anggota"; // ambil ID
                    cmbAnggota.SelectedIndex = -1;         // biar awalnya kosong
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Mysql Error Anggota: " + ex.Message);
                }
            }
        }

        private void TampilData()
        {
            try
            {
                using (MySqlConnection koneksi = new MySqlConnection(koneksiString))
                {
                    koneksi.Open();
                    string query = @"SELECT p.id_peminjaman, a.nama, b.judul, 
                                    p.tanggal_pinjam, p.tanggal_kembali
                             FROM peminjaman p
                             JOIN anggota a ON p.id_anggota = a.id_anggota
                             JOIN buku b ON p.id_Buku = b.id_Buku";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, koneksi);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewPeminjaman.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saat menampilkan data: " + ex.Message);
            }
        }


        private void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection koneksi = new MySqlConnection(koneksiString))
                {
                    koneksi.Open();

                    string query = @"INSERT INTO peminjaman 
                            (id_anggota, id_Buku, tanggal_pinjam, tanggal_kembali) 
                            VALUES (@id_anggota, @id_Buku, @tglPinjam, @tglKembali)";

                    using (MySqlCommand cmd = new MySqlCommand(query, koneksi))
                    {
                        cmd.Parameters.AddWithValue("@id_anggota", cmbAnggota.SelectedValue);
                        cmd.Parameters.AddWithValue("@id_Buku", cmbBuku.SelectedValue);
                        cmd.Parameters.AddWithValue("@tglPinjam", dtpTanggalPeminjaman.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@tglKembali", dtpTanggalKembali.Value.ToString("yyyy-MM-dd"));

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Data peminjaman berhasil disimpan!", "Informasi");
                    TampilData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saat menyimpan data: " + ex.Message);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            
            if (dataGridViewPeminjaman.SelectedRows.Count > 0)
            {
                string id = dataGridViewPeminjaman.SelectedRows[0].Cells["id_peminjaman"].Value.ToString();

                try
                {
                    using (MySqlConnection koneksi = new MySqlConnection(koneksiString))
                    {
                        koneksi.Open();
                        string query = "DELETE FROM peminjaman WHERE id_peminjaman=@id";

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

        private void btnTampil_Click(object sender, EventArgs e)
        {
         
            TampilData();
      }

        private void Peminjaman_Load_1(object sender, EventArgs e)
        {
            LoadComboBoxBuku();
            LoadComboBoxAnggota();

            // langsung tampilkan data peminjaman di DataGridView
            TampilData();

        }
    }
}
   