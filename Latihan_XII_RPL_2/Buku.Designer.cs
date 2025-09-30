namespace Latihan_XII_RPL_2
{
    partial class Buku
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
            this.lblISBN = new System.Windows.Forms.Label();
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblPengarang = new System.Windows.Forms.Label();
            this.lblPenerbit = new System.Windows.Forms.Label();
            this.txtIsbn = new System.Windows.Forms.TextBox();
            this.txtJudul = new System.Windows.Forms.TextBox();
            this.txtPengarang = new System.Windows.Forms.TextBox();
            this.txtPenerbit = new System.Windows.Forms.TextBox();
            this.dgvbuku = new System.Windows.Forms.DataGridView();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnTutup = new System.Windows.Forms.Button();
            this.btnTampil = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvbuku)).BeginInit();
            this.SuspendLayout();
            // 
            // lblISBN
            // 
            this.lblISBN.AutoSize = true;
            this.lblISBN.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblISBN.Location = new System.Drawing.Point(39, 25);
            this.lblISBN.Name = "lblISBN";
            this.lblISBN.Size = new System.Drawing.Size(57, 22);
            this.lblISBN.TabIndex = 0;
            this.lblISBN.Text = "ISBN :";
            // 
            // lblJudul
            // 
            this.lblJudul.AutoSize = true;
            this.lblJudul.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblJudul.Location = new System.Drawing.Point(39, 68);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(61, 22);
            this.lblJudul.TabIndex = 1;
            this.lblJudul.Text = "Judul  :";
            // 
            // lblPengarang
            // 
            this.lblPengarang.AutoSize = true;
            this.lblPengarang.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblPengarang.Location = new System.Drawing.Point(39, 119);
            this.lblPengarang.Name = "lblPengarang";
            this.lblPengarang.Size = new System.Drawing.Size(101, 22);
            this.lblPengarang.TabIndex = 2;
            this.lblPengarang.Text = "Pengarang  :";
            // 
            // lblPenerbit
            // 
            this.lblPenerbit.AutoSize = true;
            this.lblPenerbit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblPenerbit.Location = new System.Drawing.Point(39, 174);
            this.lblPenerbit.Name = "lblPenerbit";
            this.lblPenerbit.Size = new System.Drawing.Size(78, 22);
            this.lblPenerbit.TabIndex = 3;
            this.lblPenerbit.Text = "Penerbit :";
            // 
            // txtIsbn
            // 
            this.txtIsbn.Location = new System.Drawing.Point(141, 25);
            this.txtIsbn.Name = "txtIsbn";
            this.txtIsbn.Size = new System.Drawing.Size(202, 26);
            this.txtIsbn.TabIndex = 4;
            // 
            // txtJudul
            // 
            this.txtJudul.Location = new System.Drawing.Point(141, 68);
            this.txtJudul.Name = "txtJudul";
            this.txtJudul.Size = new System.Drawing.Size(202, 26);
            this.txtJudul.TabIndex = 5;
            // 
            // txtPengarang
            // 
            this.txtPengarang.Location = new System.Drawing.Point(141, 119);
            this.txtPengarang.Name = "txtPengarang";
            this.txtPengarang.Size = new System.Drawing.Size(202, 26);
            this.txtPengarang.TabIndex = 6;
            // 
            // txtPenerbit
            // 
            this.txtPenerbit.Location = new System.Drawing.Point(141, 174);
            this.txtPenerbit.Name = "txtPenerbit";
            this.txtPenerbit.Size = new System.Drawing.Size(202, 26);
            this.txtPenerbit.TabIndex = 7;
            // 
            // dgvbuku
            // 
            this.dgvbuku.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvbuku.Location = new System.Drawing.Point(52, 296);
            this.dgvbuku.Name = "dgvbuku";
            this.dgvbuku.RowHeadersWidth = 62;
            this.dgvbuku.RowTemplate.Height = 28;
            this.dgvbuku.Size = new System.Drawing.Size(837, 332);
            this.dgvbuku.TabIndex = 8;
            this.dgvbuku.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvbuku_CellClick);
            // 
            // btnSimpan
            // 
            this.btnSimpan.Location = new System.Drawing.Point(141, 239);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(78, 32);
            this.btnSimpan.TabIndex = 9;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnsimpan_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.Location = new System.Drawing.Point(234, 239);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(78, 32);
            this.btnHapus.TabIndex = 10;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = true;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnTutup
            // 
            this.btnTutup.Location = new System.Drawing.Point(332, 239);
            this.btnTutup.Name = "btnTutup";
            this.btnTutup.Size = new System.Drawing.Size(78, 32);
            this.btnTutup.TabIndex = 11;
            this.btnTutup.Text = "Tutup";
            this.btnTutup.UseVisualStyleBackColor = true;
            this.btnTutup.Click += new System.EventHandler(this.btnTutup_Click);
            // 
            // btnTampil
            // 
            this.btnTampil.Location = new System.Drawing.Point(39, 239);
            this.btnTampil.Name = "btnTampil";
            this.btnTampil.Size = new System.Drawing.Size(78, 32);
            this.btnTampil.TabIndex = 12;
            this.btnTampil.Text = "Tampil Data";
            this.btnTampil.UseVisualStyleBackColor = true;
            this.btnTampil.Click += new System.EventHandler(this.btnTampil_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(456, 239);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(81, 31);
            this.button1.TabIndex = 13;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // Buku
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(910, 668);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnTampil);
            this.Controls.Add(this.btnTutup);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.dgvbuku);
            this.Controls.Add(this.txtPenerbit);
            this.Controls.Add(this.txtPengarang);
            this.Controls.Add(this.txtJudul);
            this.Controls.Add(this.txtIsbn);
            this.Controls.Add(this.lblPenerbit);
            this.Controls.Add(this.lblPengarang);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.lblISBN);
            this.Name = "Buku";
            this.Text = "Buku";
            this.Load += new System.EventHandler(this.Buku_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvbuku)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblISBN;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblPengarang;
        private System.Windows.Forms.Label lblPenerbit;
        private System.Windows.Forms.TextBox txtIsbn;
        private System.Windows.Forms.TextBox txtJudul;
        private System.Windows.Forms.TextBox txtPengarang;
        private System.Windows.Forms.TextBox txtPenerbit;
        private System.Windows.Forms.DataGridView dgvbuku;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnTutup;
        private System.Windows.Forms.Button btnTampil;
        private System.Windows.Forms.Button button1;
    }
}