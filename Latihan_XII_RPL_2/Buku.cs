using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Latihan_XII_RPL_2
{
    public partial class Buku : Form
    {
        public Buku()
        {
            InitializeComponent();
        }

        private void refreshData()
        {

            MySqlConnection conn = new MySqlConnection("server=localhost;database=dbperpustakaan;uid=root;pwd=;");
            try
            {
                conn.Open();
                string query = "SELECT * FROM Buku";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvbuku.DataSource = dt;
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
        private void btnsimpan_Click(object sender, EventArgs e)
        {
            // 🔹 Validasi data kosong
            if (string.IsNullOrWhiteSpace(txtIsbn.Text) ||
                string.IsNullOrWhiteSpace(txtJudul.Text) ||
                string.IsNullOrWhiteSpace(txtPenerbit.Text) ||
                string.IsNullOrWhiteSpace(txtPengarang.Text))
            {
                MessageBox.Show("Harap isi semua data sebelum menyimpan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // hentikan proses simpan
            }

            MySqlConnection conn = new MySqlConnection("server=localhost;database=dbperpustakaan;uid=root;pwd=;");
            try
            {
                conn.Open();
                string query = "INSERT INTO buku(isbn, judul, penerbit, pengarang) VALUES(@isbn, @judul, @penerbit, @pengarang)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@isbn", txtIsbn.Text);
                cmd.Parameters.AddWithValue("@judul", txtJudul.Text);
                cmd.Parameters.AddWithValue("@penerbit", txtPenerbit.Text);
                cmd.Parameters.AddWithValue("@pengarang", txtPengarang.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Data Berhasil di Simpan!");

                // 🔹 otomatis refresh DataGridView
                btnTampil.PerformClick();
                kosongkanFrom();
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

        private void tampilData()
        {
            txtIsbn.Text = dgvbuku.SelectedCells[1].Value.ToString();
            txtJudul.Text = dgvbuku.SelectedCells[2].Value.ToString();
            txtPenerbit.Text = dgvbuku.SelectedCells[3].Value.ToString();
            txtPengarang.Text = dgvbuku.SelectedCells[4].Value.ToString();
        }
        private void kosongkanFrom()
        {
            txtIsbn.Clear();
            txtJudul.Clear();
            txtPenerbit.Clear();
            txtPengarang.Clear();
        }

        private void btnTampil_Click(object sender, EventArgs e)
        {
         refreshData();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
       
            if (dgvbuku.SelectedRows.Count > 0)
            {
                // ambil nilai ISBN dari baris yang dipilih
                string isbn = dgvbuku.SelectedRows[0].Cells["isbn"].Value.ToString();

                var konfirmasi = MessageBox.Show("Yakin ingin menghapus buku dengan ISBN: " + isbn + " ?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (konfirmasi == DialogResult.Yes)
                {
                    string koneksi = "server=localhost;database=dbperpustakaan;uid=root;pwd=;";
                    using (MySqlConnection conn = new MySqlConnection(koneksi))
                    {
                        try
                        {
                            conn.Open();
                            string query = "DELETE FROM buku WHERE isbn = @isbn";
                            MySqlCommand cmd = new MySqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@isbn", isbn);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Data berhasil dihapus!");

                            // refresh DataGridView
                            refreshData();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("MySQL Error dengan info: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Silakan pilih data yang ingin dihapus terlebih dahulu.");
            }
        }

       
        private void btnTutup_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Apakah Anda yakin ingin menutup aplikasi?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit(); // atau this.Close(); tergantung kebutuhan
            }
        }

        private void Buku_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Selamat Datang.");
            refreshData();
        }

        private void dgvbuku_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            tampilData();
        }
    }
}

    