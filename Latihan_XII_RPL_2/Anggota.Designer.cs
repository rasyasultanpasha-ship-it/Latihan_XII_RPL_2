namespace Latihan_XII_RPL_2
{
    partial class Anggota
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
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.lblIdAnggota = new System.Windows.Forms.Label();
            this.lblNama = new System.Windows.Forms.Label();
            this.lblAlamat = new System.Windows.Forms.Label();
            this.lblTelepon = new System.Windows.Forms.Label();
            this.rdbLakilaki = new System.Windows.Forms.RadioButton();
            this.lblJenisKelamin = new System.Windows.Forms.Label();
            this.rdbPerempuan = new System.Windows.Forms.RadioButton();
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.txtAlamat = new System.Windows.Forms.TextBox();
            this.txtTelepon = new System.Windows.Forms.TextBox();
            this.lbltanggalLahir = new System.Windows.Forms.Label();
            this.dtTanggalLahir = new System.Windows.Forms.DateTimePicker();
            this.lblJurusan = new System.Windows.Forms.Label();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.cmbJurusan = new System.Windows.Forms.ComboBox();
            this.btnKeluar = new System.Windows.Forms.Button();
            this.btnhappus = new System.Windows.Forms.Button();
            this.dgvAnggota = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnggota)).BeginInit();
            this.SuspendLayout();
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // lblIdAnggota
            // 
            this.lblIdAnggota.AutoSize = true;
            this.lblIdAnggota.Location = new System.Drawing.Point(13, 53);
            this.lblIdAnggota.Name = "lblIdAnggota";
            this.lblIdAnggota.Size = new System.Drawing.Size(88, 20);
            this.lblIdAnggota.TabIndex = 0;
            this.lblIdAnggota.Text = "Id Anggota";
            // 
            // lblNama
            // 
            this.lblNama.AutoSize = true;
            this.lblNama.Location = new System.Drawing.Point(12, 91);
            this.lblNama.Name = "lblNama";
            this.lblNama.Size = new System.Drawing.Size(51, 20);
            this.lblNama.TabIndex = 1;
            this.lblNama.Text = "Nama";
            // 
            // lblAlamat
            // 
            this.lblAlamat.AutoSize = true;
            this.lblAlamat.Location = new System.Drawing.Point(13, 131);
            this.lblAlamat.Name = "lblAlamat";
            this.lblAlamat.Size = new System.Drawing.Size(59, 20);
            this.lblAlamat.TabIndex = 2;
            this.lblAlamat.Text = "Alamat";
            // 
            // lblTelepon
            // 
            this.lblTelepon.AutoSize = true;
            this.lblTelepon.Location = new System.Drawing.Point(13, 171);
            this.lblTelepon.Name = "lblTelepon";
            this.lblTelepon.Size = new System.Drawing.Size(66, 20);
            this.lblTelepon.TabIndex = 3;
            this.lblTelepon.Text = "Telepon";
            // 
            // rdbLakilaki
            // 
            this.rdbLakilaki.AutoSize = true;
            this.rdbLakilaki.Location = new System.Drawing.Point(129, 208);
            this.rdbLakilaki.Name = "rdbLakilaki";
            this.rdbLakilaki.Size = new System.Drawing.Size(91, 24);
            this.rdbLakilaki.TabIndex = 4;
            this.rdbLakilaki.TabStop = true;
            this.rdbLakilaki.Text = "Laki-laki\r\n";
            this.rdbLakilaki.UseVisualStyleBackColor = true;
            // 
            // lblJenisKelamin
            // 
            this.lblJenisKelamin.AutoSize = true;
            this.lblJenisKelamin.Location = new System.Drawing.Point(12, 212);
            this.lblJenisKelamin.Name = "lblJenisKelamin";
            this.lblJenisKelamin.Size = new System.Drawing.Size(106, 20);
            this.lblJenisKelamin.TabIndex = 5;
            this.lblJenisKelamin.Text = "Jenis Kelamin";
            // 
            // rdbPerempuan
            // 
            this.rdbPerempuan.AutoSize = true;
            this.rdbPerempuan.Location = new System.Drawing.Point(238, 208);
            this.rdbPerempuan.Name = "rdbPerempuan";
            this.rdbPerempuan.Size = new System.Drawing.Size(116, 24);
            this.rdbPerempuan.TabIndex = 6;
            this.rdbPerempuan.TabStop = true;
            this.rdbPerempuan.Text = "Perempuan";
            this.rdbPerempuan.UseVisualStyleBackColor = true;
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(129, 47);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(225, 26);
            this.txtId.TabIndex = 7;
            // 
            // txtNama
            // 
            this.txtNama.Location = new System.Drawing.Point(129, 91);
            this.txtNama.Name = "txtNama";
            this.txtNama.Size = new System.Drawing.Size(225, 26);
            this.txtNama.TabIndex = 8;
            // 
            // txtAlamat
            // 
            this.txtAlamat.Location = new System.Drawing.Point(129, 131);
            this.txtAlamat.Name = "txtAlamat";
            this.txtAlamat.Size = new System.Drawing.Size(225, 26);
            this.txtAlamat.TabIndex = 9;
            // 
            // txtTelepon
            // 
            this.txtTelepon.Location = new System.Drawing.Point(129, 168);
            this.txtTelepon.Name = "txtTelepon";
            this.txtTelepon.Size = new System.Drawing.Size(225, 26);
            this.txtTelepon.TabIndex = 10;
            // 
            // lbltanggalLahir
            // 
            this.lbltanggalLahir.AutoSize = true;
            this.lbltanggalLahir.Location = new System.Drawing.Point(12, 249);
            this.lbltanggalLahir.Name = "lbltanggalLahir";
            this.lbltanggalLahir.Size = new System.Drawing.Size(105, 20);
            this.lbltanggalLahir.TabIndex = 11;
            this.lbltanggalLahir.Text = "Tanggal Lahir";
            // 
            // dtTanggalLahir
            // 
            this.dtTanggalLahir.CustomFormat = "yyyy-MM-dd";
            this.dtTanggalLahir.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTanggalLahir.Location = new System.Drawing.Point(129, 249);
            this.dtTanggalLahir.Name = "dtTanggalLahir";
            this.dtTanggalLahir.Size = new System.Drawing.Size(200, 26);
            this.dtTanggalLahir.TabIndex = 12;
            // 
            // lblJurusan
            // 
            this.lblJurusan.AutoSize = true;
            this.lblJurusan.Location = new System.Drawing.Point(18, 296);
            this.lblJurusan.Name = "lblJurusan";
            this.lblJurusan.Size = new System.Drawing.Size(66, 20);
            this.lblJurusan.TabIndex = 14;
            this.lblJurusan.Text = "Jurusan";
            // 
            // btnSimpan
            // 
            this.btnSimpan.Location = new System.Drawing.Point(22, 344);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(79, 36);
            this.btnSimpan.TabIndex = 15;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // cmbJurusan
            // 
            this.cmbJurusan.FormattingEnabled = true;
            this.cmbJurusan.Items.AddRange(new object[] {
            "RPL",
            "TKJ",
            "MM",
            "DKV",
            "OTKP"});
            this.cmbJurusan.Location = new System.Drawing.Point(129, 287);
            this.cmbJurusan.Name = "cmbJurusan";
            this.cmbJurusan.Size = new System.Drawing.Size(121, 28);
            this.cmbJurusan.TabIndex = 16;
            // 
            // btnKeluar
            // 
            this.btnKeluar.Location = new System.Drawing.Point(238, 344);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(77, 36);
            this.btnKeluar.TabIndex = 17;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.UseVisualStyleBackColor = true;
            // 
            // btnhappus
            // 
            this.btnhappus.Location = new System.Drawing.Point(129, 344);
            this.btnhappus.Name = "btnhappus";
            this.btnhappus.Size = new System.Drawing.Size(77, 36);
            this.btnhappus.TabIndex = 18;
            this.btnhappus.Text = "Hapus";
            this.btnhappus.UseVisualStyleBackColor = true;
            this.btnhappus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // dgvAnggota
            // 
            this.dgvAnggota.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAnggota.Location = new System.Drawing.Point(22, 443);
            this.dgvAnggota.Name = "dgvAnggota";
            this.dgvAnggota.RowHeadersWidth = 62;
            this.dgvAnggota.RowTemplate.Height = 28;
            this.dgvAnggota.Size = new System.Drawing.Size(778, 313);
            this.dgvAnggota.TabIndex = 19;
            // 
            // Anggota
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(878, 778);
            this.Controls.Add(this.dgvAnggota);
            this.Controls.Add(this.btnhappus);
            this.Controls.Add(this.btnKeluar);
            this.Controls.Add(this.cmbJurusan);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.lblJurusan);
            this.Controls.Add(this.dtTanggalLahir);
            this.Controls.Add(this.lbltanggalLahir);
            this.Controls.Add(this.txtTelepon);
            this.Controls.Add(this.txtAlamat);
            this.Controls.Add(this.txtNama);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.rdbPerempuan);
            this.Controls.Add(this.lblJenisKelamin);
            this.Controls.Add(this.rdbLakilaki);
            this.Controls.Add(this.lblTelepon);
            this.Controls.Add(this.lblNama);
            this.Controls.Add(this.lblAlamat);
            this.Controls.Add(this.lblIdAnggota);
            this.Name = "Anggota";
            this.Text = "Anggota";
            this.Load += new System.EventHandler(this.Anggota_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnggota)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private System.Windows.Forms.RadioButton rdbLakilaki;
        private System.Windows.Forms.Label lblTelepon;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.Label lblAlamat;
        private System.Windows.Forms.Label lblIdAnggota;
        private System.Windows.Forms.Label lblJenisKelamin;
        private System.Windows.Forms.RadioButton rdbPerempuan;
        private System.Windows.Forms.Label lblJurusan;
        private System.Windows.Forms.DateTimePicker dtTanggalLahir;
        private System.Windows.Forms.Label lbltanggalLahir;
        private System.Windows.Forms.TextBox txtTelepon;
        private System.Windows.Forms.TextBox txtAlamat;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.ComboBox cmbJurusan;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnhappus;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.DataGridView dgvAnggota;
    }
}