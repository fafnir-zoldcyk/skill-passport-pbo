using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace skillpass
{
    public partial class Form2 : Form
    {
        private SqlCommand cmd;
        private DataSet ds;
        private SqlDataAdapter adapter;
        Connection connection = new Connection();
        public string nama;
        private string iduser { get; set; } 
        public Form2(string username, string iduser)
        {
            InitializeComponent();
            nama = username;
            this.iduser = iduser;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            label1.Text = "Selamat datang " + nama;

            SqlConnection conn = connection.GetConnection();
            try
            {
                conn.Open();

                string query = "SELECT id_produk,nama_produk,harga,stok,deskripsi,gambar_produk,tanggal_upload FROM produk";
                cmd = new SqlCommand(query, conn);

                ds = new DataSet();
                adapter = new SqlDataAdapter(cmd);

                adapter.Fill(ds, "produk");

                dataGridView1.DataSource = ds.Tables["produk"];

                dataGridView1.Columns["id_produk"].HeaderText = "ID";
                dataGridView1.Columns["nama_produk"].HeaderText = "Nama Produk";
                dataGridView1.Columns["harga"].HeaderText = "Harga";
                dataGridView1.Columns["stok"].HeaderText = "Stock";
                dataGridView1.Columns["deskripsi"].HeaderText = "Deskripsi";
                dataGridView1.Columns["gambar_produk"].Visible = false;
                dataGridView1.Columns["tanggal_upload"].HeaderText = "Tanggal Upload";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selected = dataGridView1.Rows[e.RowIndex];

                // ID
                txtid.Text = selected.Cells["id_produk"].Value.ToString();

                // Nama
                txtnama.Text = selected.Cells["nama_produk"].Value.ToString();

                // Harga
                txtharga.Text = selected.Cells["harga"].Value.ToString();

                // Stok
                txtstok.Text = selected.Cells["stok"].Value.ToString();

                // Deskripsi
                txtdeskripsi.Text = selected.Cells["deskripsi"].Value.ToString();

                // Gambar produk (filename)
                string filename = selected.Cells["gambar_produk"].Value.ToString();
                string folder = Path.Combine(Application.StartupPath, "Images");
                string path = Path.Combine(folder, filename);

                txtgambar.Text = filename;

                // Load gambar
                pictureBox1.Image = File.Exists(path) ? Image.FromFile(path) : null;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Mengambil nilai dari form
                string nama = txtnama.Text.Trim();
                string hargaText = txtharga.Text.Trim();
                string stokText = txtstok.Text.Trim();
                string deskripsi = txtdeskripsi.Text.Trim();
                string gambar_produk = txtgambar.Text.Trim();   // path
                DateTime tanggal_upload = DateTime.Now;

                // Validasi input
                if (string.IsNullOrWhiteSpace(nama))
                {
                    MessageBox.Show("Nama produk jangan kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(hargaText, out decimal harga) || harga <= 0)
                {
                    MessageBox.Show("Harga harus berupa angka valid dan lebih dari 0.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(stokText, out int stok) || stok <= 0)
                {
                    MessageBox.Show("Stok harus berupa angka valid dan minimal 0.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(gambar_produk) || !File.Exists(gambar_produk))
                {
                    MessageBox.Show("Gambar tidak valid atau belum dipilih.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string imagefolder = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(imagefolder))
                    Directory.CreateDirectory(imagefolder);

                string filename = Path.GetFileName(gambar_produk);
                string target = Path.Combine(imagefolder, filename);

                // Menyalin gambar ke folder tujuan
                File.Copy(gambar_produk, target, true);

                //// Ambil ID pengguna saat ini (contohnya dari sesi atau variabel global)
                //int iduser = GetCure();  // Pastikan metode ini mengembalikan ID pengguna yang valid.

                //if (iduser <= 0)
                //{
                //    MessageBox.Show("ID pengguna tidak valid.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    return;
                //}

                using (SqlConnection conn = connection.GetConnection())
                {
                    conn.Open();

                    // Generate ID produk baru
                    string lastquery = "SELECT TOP 1 id_produk FROM produk ORDER BY id_produk DESC";
                    SqlCommand sqlCommand = new SqlCommand(lastquery, conn);
                    object result = sqlCommand.ExecuteScalar();
                    int newid = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) + 1 : 1;

                    // Query untuk memasukkan data produk baru
                    string insertquery = @"INSERT INTO produk (id_produk, id_user, nama_produk, harga, stok, deskripsi, gambar_produk, tanggal_upload) VALUES (@id, @iduser, @nama, @harga, @stok, @deskripsi, @gambar_produk, @tanggal_upload)";
                    SqlCommand cmd = new SqlCommand(insertquery, conn);
                    cmd.Parameters.AddWithValue("@id", newid);
                    cmd.Parameters.AddWithValue("@iduser", iduser);  // Pastikan @iduser diisi dengan nilai yang valid
                    cmd.Parameters.AddWithValue("@nama", nama);
                    cmd.Parameters.AddWithValue("@harga", harga);
                    cmd.Parameters.AddWithValue("@stok", stok);
                    cmd.Parameters.AddWithValue("@deskripsi", deskripsi);
                    cmd.Parameters.AddWithValue("@gambar_produk", filename);
                    cmd.Parameters.AddWithValue("@tanggal_upload", tanggal_upload);

                    // Eksekusi query
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Data berhasil ditambahkan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh form setelah input berhasil
                Form2_Load(sender, e);

                // Clear form fields
                txtid.Clear();
                txtdeskripsi.Clear();
                txtstok.Clear();
                txtnama.Clear();
                txtharga.Clear();
                txttanggal.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtid.Text, out int itemid))
            {
                MessageBox.Show("ID tidak valid.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string nama = txtnama.Text.Trim();
            string hargaText = txtharga.Text.Trim();
            string stokText = txtstok.Text.Trim();
            string deskripsi = txtdeskripsi.Text.Trim();
            string gambar_baru = txtgambar.Text.Trim();
            DateTime tanggal_upload = DateTime.Now;

            // Validasi nama
            if (string.IsNullOrEmpty(nama))
            {
                MessageBox.Show("Nama tidak boleh kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validasi harga
            if (!decimal.TryParse(hargaText, out decimal harga) || harga <= 0)
            {
                MessageBox.Show("Harga harus berupa angka valid dan lebih dari 0.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi stok
            if (!int.TryParse(stokText, out int stok) || stok < 0)
            {
                MessageBox.Show("Stok harus berupa angka valid dan minimal 0.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Folder penyimpanan gambar
            string folder = Path.Combine(Application.StartupPath, "Images");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            try
            {
                using (SqlConnection conn = connection.GetConnection())
                {
                    conn.Open();

                    // Ambil gambar lama
                    string selectquery = "SELECT gambar_produk FROM produk WHERE id_produk = @id";
                    SqlCommand cmd = new SqlCommand(selectquery, conn);
                    cmd.Parameters.AddWithValue("@id", itemid);

                    string oldfilename = cmd.ExecuteScalar()?.ToString() ?? string.Empty;
                    string oldfullpath = string.IsNullOrEmpty(oldfilename) ? null : Path.Combine(folder, oldfilename);

                    string newfilename = oldfilename;

                    // Jika ada gambar baru
                    if (!string.IsNullOrEmpty(gambar_baru) && File.Exists(gambar_baru))
                    {
                        string selectedfile = Path.GetFileName(gambar_baru);
                        string targetpath = Path.Combine(folder, selectedfile);
                        if (pictureBox1.Image != null)
                        {
                            pictureBox1.Image.Dispose();
                            pictureBox1.Image = null;
                        }


                        File.Copy(gambar_baru, targetpath, true);

                        if (!selectedfile.Equals(oldfilename, StringComparison.OrdinalIgnoreCase))
                        {
                            if (!string.IsNullOrEmpty(oldfullpath) && File.Exists(oldfullpath) && !IsFileInUse(oldfullpath))
                            {
                                File.Delete(oldfullpath);

                            }
                            newfilename = selectedfile;

                        }

                        // Query update
                        string updatequery = @"UPDATE produk SET nama_produk=@nama,harga=@harga,stok=@stok,deskripsi=@deskripsi,gambar_produk=@gambar_produk,tanggal_upload=@tanggal_upload WHERE id_produk=@id";

                        SqlCommand updatecmd = new SqlCommand(updatequery, conn);

                        updatecmd.Parameters.AddWithValue("@nama", nama);
                        updatecmd.Parameters.AddWithValue("@harga", harga);
                        updatecmd.Parameters.AddWithValue("@stok", stok);
                        updatecmd.Parameters.AddWithValue("@deskripsi", deskripsi);
                        updatecmd.Parameters.AddWithValue("@gambar_produk", newfilename);
                        updatecmd.Parameters.AddWithValue("@tanggal_upload", tanggal_upload);
                        updatecmd.Parameters.AddWithValue("@id", itemid);

                        updatecmd.ExecuteNonQuery();

                        MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Form2_Load(sender, e);

                        txtid.Clear();
                        txtnama.Clear();
                        txtharga.Clear();
                        txtstok.Clear();
                        txtdeskripsi.Clear();
                        txtgambar.Clear();
                        pictureBox1.Image = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private bool IsFileInUse(string filepath)
        {
            try
            {
                using (FileStream fs = new FileStream(filepath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    return false;
                }
            }
            catch (IOException)
            {
                return true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtid.Text))
                {
                    MessageBox.Show("Pilih item yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validasi ID
                if (!int.TryParse(txtid.Text, out int itemId))
                {
                    MessageBox.Show("ID tidak valid.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = MessageBox.Show("Apakah Anda yakin ingin menghapus item ini?",
                                              "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.No)
                    return;

                string folder = Path.Combine(Application.StartupPath, "Images");

                using (SqlConnection sql = connection.GetConnection())
                {
                    sql.Open();

                    // Ambil nama file gambar_produk sebelum dihapus
                    string getImageQuery = "SELECT gambar_produk FROM produk WHERE id_produk = @id_produk";
                    SqlCommand getImgCmd = new SqlCommand(getImageQuery, sql);
                    getImgCmd.Parameters.AddWithValue("@id_produk", itemId);

                    string imagename = getImgCmd.ExecuteScalar()?.ToString() ?? "";

                    // Hapus data dari database
                    string deleteQuery = "DELETE FROM produk WHERE id_produk = @id_produk";
                    SqlCommand command = new SqlCommand(deleteQuery, sql);
                    command.Parameters.AddWithValue("@id_produk", itemId);
                    command.ExecuteNonQuery();

                    // Hapus file gambar jika ada
                    if (!string.IsNullOrEmpty(imagename))
                    {
                        string imagepath = Path.Combine(folder, imagename);

                        pictureBox1.Image?.Dispose();

                        if (File.Exists(imagepath))
                            File.Delete(imagepath);
                    }
                }

                MessageBox.Show("Item berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reload form
                Form2_Load(sender, e);

                // Bersihkan input
                txtid.Clear();
                txtnama.Clear();
                txtharga.Clear();
                txtstok.Clear();
                txtdeskripsi.Clear();
                pictureBox1.Image = null;
                txttanggal.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.webp;*.gif";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                // textbox untuk gambar_produk
                txtgambar.Text = dialog.FileName;

                // tampilkan di pictureBox
                pictureBox1.Image = Image.FromFile(dialog.FileName);
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadData(textBox1.Text);
        }
        private void LoadData(string search = "")
        {
            try
            {
                SqlConnection conn = connection.GetConnection();
                conn.Open();

                string query = "SELECT * FROM produk WHERE id_user=@iduser";
                if (!string.IsNullOrEmpty(search))
                    query += " AND (nama_produk LIKE @search OR deskripsi LIKE @search)";

                cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@iduser", iduser);
                if (!string.IsNullOrEmpty(search))
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                adapter = new SqlDataAdapter(cmd);
                ds = new DataSet();
                adapter.Fill(ds, "produk");

                dataGridView1.DataSource = ds.Tables["produk"];
                dataGridView1.Columns["id_produk"].HeaderText = "ID";
                dataGridView1.Columns["nama_produk"].HeaderText = "Nama Produk";
                dataGridView1.Columns["harga"].HeaderText = "Harga";
                dataGridView1.Columns["stok"].HeaderText = "Stok";
                dataGridView1.Columns["deskripsi"].HeaderText = "Deskripsi";
                dataGridView1.Columns["gambar_produk"].Visible = false;
                dataGridView1.Columns["tanggal_upload"].HeaderText = "Tanggal Upload";

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apakah anda yakin untuk Log out", "Peringatan", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Form1 loginform = new Form1();
                loginform.Show();
                this.Close();
            }
        }
    }
}
