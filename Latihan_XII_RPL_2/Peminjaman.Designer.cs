namespace Latihan_XII_RPL_2
{
    partial class Peminjaman
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTanggalPeminjaman = new System.Windows.Forms.Label();
            this.lblTanggakKembali = new System.Windows.Forms.Label();
            this.txtIdPeminjaman = new System.Windows.Forms.TextBox();
            this.lblIdPeminjaman = new System.Windows.Forms.Label();
            this.dataGridViewPeminjaman = new System.Windows.Forms.DataGridView();
            this.dtpTanggalPeminjaman = new System.Windows.Forms.DateTimePicker();
            this.dtpTanggalKembali = new System.Windows.Forms.DateTimePicker();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.lblBuku = new System.Windows.Forms.Label();
            this.lblAnggota = new System.Windows.Forms.Label();
            this.btnTampil = new System.Windows.Forms.Button();
            this.cmbBuku = new System.Windows.Forms.ComboBox();
            this.cmbAnggota = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPeminjaman)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTanggalPeminjaman
            // 
            this.lblTanggalPeminjaman.AutoSize = true;
            this.lblTanggalPeminjaman.Location = new System.Drawing.Point(22, 197);
            this.lblTanggalPeminjaman.Name = "lblTanggalPeminjaman";
            this.lblTanggalPeminjaman.Size = new System.Drawing.Size(157, 20);
            this.lblTanggalPeminjaman.TabIndex = 0;
            this.lblTanggalPeminjaman.Text = "Tanggal Peminjaman";
            // 
            // lblTanggakKembali
            // 
            this.lblTanggakKembali.AutoSize = true;
            this.lblTanggakKembali.Location = new System.Drawing.Point(22, 244);
            this.lblTanggakKembali.Name = "lblTanggakKembali";
            this.lblTanggakKembali.Size = new System.Drawing.Size(126, 20);
            this.lblTanggakKembali.TabIndex = 1;
            this.lblTanggakKembali.Text = "Tanggal Kembali";
            // 
            // txtIdPeminjaman
            // 
            this.txtIdPeminjaman.Location = new System.Drawing.Point(236, 41);
            this.txtIdPeminjaman.Name = "txtIdPeminjaman";
            this.txtIdPeminjaman.Size = new System.Drawing.Size(205, 26);
            this.txtIdPeminjaman.TabIndex = 4;
            // 
            // lblIdPeminjaman
            // 
            this.lblIdPeminjaman.AutoSize = true;
            this.lblIdPeminjaman.Location = new System.Drawing.Point(22, 41);
            this.lblIdPeminjaman.Name = "lblIdPeminjaman";
            this.lblIdPeminjaman.Size = new System.Drawing.Size(114, 20);
            this.lblIdPeminjaman.TabIndex = 5;
            this.lblIdPeminjaman.Text = "Id Peminjaman";
            // 
            // dataGridViewPeminjaman
            // 
            this.dataGridViewPeminjaman.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPeminjaman.Location = new System.Drawing.Point(26, 391);
            this.dataGridViewPeminjaman.Name = "dataGridViewPeminjaman";
            this.dataGridViewPeminjaman.RowHeadersWidth = 62;
            this.dataGridViewPeminjaman.RowTemplate.Height = 28;
            this.dataGridViewPeminjaman.Size = new System.Drawing.Size(915, 351);
            this.dataGridViewPeminjaman.TabIndex = 6;
            // 
            // dtpTanggalPeminjaman
            // 
            this.dtpTanggalPeminjaman.CustomFormat = "yyyy-MM-dd";
            this.dtpTanggalPeminjaman.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTanggalPeminjaman.Location = new System.Drawing.Point(236, 190);
            this.dtpTanggalPeminjaman.Name = "dtpTanggalPeminjaman";
            this.dtpTanggalPeminjaman.Size = new System.Drawing.Size(200, 26);
            this.dtpTanggalPeminjaman.TabIndex = 7;
            // 
            // dtpTanggalKembali
            // 
            this.dtpTanggalKembali.CustomFormat = "yyyy-MM-dd";
            this.dtpTanggalKembali.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTanggalKembali.Location = new System.Drawing.Point(236, 244);
            this.dtpTanggalKembali.Name = "dtpTanggalKembali";
            this.dtpTanggalKembali.Size = new System.Drawing.Size(200, 26);
            this.dtpTanggalKembali.TabIndex = 8;
            // 
            // btnSimpan
            // 
            this.btnSimpan.Location = new System.Drawing.Point(52, 316);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(84, 32);
            this.btnSimpan.TabIndex = 9;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.Location = new System.Drawing.Point(170, 316);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(84, 32);
            this.btnHapus.TabIndex = 10;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = true;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // lblBuku
            // 
            this.lblBuku.AutoSize = true;
            this.lblBuku.Location = new System.Drawing.Point(22, 89);
            this.lblBuku.Name = "lblBuku";
            this.lblBuku.Size = new System.Drawing.Size(64, 20);
            this.lblBuku.TabIndex = 12;
            this.lblBuku.Text = "Id Buku";
            // 
            // lblAnggota
            // 
            this.lblAnggota.AutoSize = true;
            this.lblAnggota.Location = new System.Drawing.Point(22, 138);
            this.lblAnggota.Name = "lblAnggota";
            this.lblAnggota.Size = new System.Drawing.Size(88, 20);
            this.lblAnggota.TabIndex = 14;
            this.lblAnggota.Text = "Id Anggota";
            // 
            // btnTampil
            // 
            this.btnTampil.Location = new System.Drawing.Point(292, 316);
            this.btnTampil.Name = "btnTampil";
            this.btnTampil.Size = new System.Drawing.Size(180, 32);
            this.btnTampil.TabIndex = 15;
            this.btnTampil.Text = "Tampilkan Data";
            this.btnTampil.UseVisualStyleBackColor = true;
            this.btnTampil.Click += new System.EventHandler(this.btnTampil_Click);
            // 
            // cmbBuku
            // 
            this.cmbBuku.FormattingEnabled = true;
            this.cmbBuku.Location = new System.Drawing.Point(236, 89);
            this.cmbBuku.Name = "cmbBuku";
            this.cmbBuku.Size = new System.Drawing.Size(205, 28);
            this.cmbBuku.TabIndex = 16;
            // 
            // cmbAnggota
            // 
            this.cmbAnggota.FormattingEnabled = true;
            this.cmbAnggota.Location = new System.Drawing.Point(236, 138);
            this.cmbAnggota.Name = "cmbAnggota";
            this.cmbAnggota.Size = new System.Drawing.Size(205, 28);
            this.cmbAnggota.TabIndex = 17;
            // 
            // Peminjaman
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1138, 679);
            this.Controls.Add(this.cmbAnggota);
            this.Controls.Add(this.cmbBuku);
            this.Controls.Add(this.btnTampil);
            this.Controls.Add(this.lblAnggota);
            this.Controls.Add(this.lblBuku);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.dtpTanggalKembali);
            this.Controls.Add(this.dtpTanggalPeminjaman);
            this.Controls.Add(this.dataGridViewPeminjaman);
            this.Controls.Add(this.lblIdPeminjaman);
            this.Controls.Add(this.txtIdPeminjaman);
            this.Controls.Add(this.lblTanggakKembali);
            this.Controls.Add(this.lblTanggalPeminjaman);
            this.Name = "Peminjaman";
            this.Text = "Peminjaman";
            this.Load += new System.EventHandler(this.Peminjaman_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPeminjaman)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTanggalPeminjaman;
        private System.Windows.Forms.Label lblTanggakKembali;
        private System.Windows.Forms.TextBox txtIdPeminjaman;
        private System.Windows.Forms.Label lblIdPeminjaman;
        private System.Windows.Forms.DataGridView dataGridViewPeminjaman;
        private System.Windows.Forms.DateTimePicker dtpTanggalPeminjaman;
        private System.Windows.Forms.DateTimePicker dtpTanggalKembali;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Label lblBuku;
        private System.Windows.Forms.Label lblAnggota;
        private System.Windows.Forms.Button btnTampil;
        private System.Windows.Forms.ComboBox cmbBuku;
        private System.Windows.Forms.ComboBox cmbAnggota;
    }
}