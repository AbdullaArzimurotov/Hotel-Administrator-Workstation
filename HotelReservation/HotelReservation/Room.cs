using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace HotelReservation
{
    public partial class Room : Form
    {
        NpgsqlConnection baglanti = new NpgsqlConnection("server=localhost; port=5432; Database=HotelManagementDB; Username=postgres; password=1213");
        string selectedImagePath = "";

        public Room()
        {
            InitializeComponent();
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            try
            {
                string sorgu = "SELECT roomid, capacity, roomtypeid, price, situation FROM public.rooms ORDER BY roomid ASC";
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                dataGridView1.Columns[0].HeaderText = "№ Номера";
                dataGridView1.Columns[1].HeaderText = "Мест";
                dataGridView1.Columns[2].HeaderText = "Тип (ID)";
                dataGridView1.Columns[3].HeaderText = "Цена";
                dataGridView1.Columns[4].HeaderText = "Свободен";
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Images|*.jpg;*.jpeg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName;
                pictureBox1.Image = Image.FromFile(selectedImagePath);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Tekshiruv 1: Maydonlar bo'shligini tekshirish
            if (string.IsNullOrWhiteSpace(textRoomID.Text) || string.IsNullOrWhiteSpace(textPrice.Text))
            {
                MessageBox.Show("Пожалуйста, заполните Номер и Цену!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tekshiruv 2: Raqam kiritilganini tekshirish
            if (!int.TryParse(textRoomID.Text, out int rid) || !int.TryParse(textPrice.Text, out int pr))
            {
                MessageBox.Show("В полях 'Номер' и 'Цена' должны быть только цифры!", "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                byte[] imageBytes = null;
                if (!string.IsNullOrEmpty(selectedImagePath)) { imageBytes = File.ReadAllBytes(selectedImagePath); }

                baglanti.Open();
                string sorgu = "INSERT INTO public.rooms (roomid, capacity, roomtypeid, price, situation, room_image) VALUES (@p1, @p2, @p3, @p4, @p5, @p6)";
                NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", rid);
                komut.Parameters.AddWithValue("@p2", int.Parse(textCapacity.Text));
                komut.Parameters.AddWithValue("@p3", int.Parse(textRoomType.Text));
                komut.Parameters.AddWithValue("@p4", pr);
                komut.Parameters.AddWithValue("@p5", bool.Parse(textSituation.Text));
                komut.Parameters.AddWithValue("@p6", (object)imageBytes ?? DBNull.Value);

                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Номер успешно добавлен!", "Успех");
                btnList_Click(sender, e);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                baglanti.Close();
                MessageBox.Show("Номер с таким ID уже существует!", "Ошибка уникальности", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textRoomID.Text, out int id)) return;
            try
            {
                baglanti.Open();
                NpgsqlCommand cmd = new NpgsqlCommand("DELETE FROM public.rooms WHERE roomid=@p1", baglanti);
                cmd.Parameters.AddWithValue("@p1", id);
                cmd.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Номер удален.");
                btnList_Click(sender, e);
            }
            catch (Exception ex) { if (baglanti.State == ConnectionState.Open) baglanti.Close(); MessageBox.Show(ex.Message); }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textRoomID.Text = row.Cells[0].Value?.ToString();
                textCapacity.Text = row.Cells[1].Value?.ToString();
                textRoomType.Text = row.Cells[2].Value?.ToString();
                textPrice.Text = row.Cells[3].Value?.ToString();
                textSituation.Text = row.Cells[4].Value?.ToString();
                LoadImageFromDB(int.Parse(textRoomID.Text));
            }
        }

        private void LoadImageFromDB(int roomId)
        {
            try
            {
                baglanti.Open();
                NpgsqlCommand cmd = new NpgsqlCommand("SELECT room_image FROM public.rooms WHERE roomid = @id", baglanti);
                cmd.Parameters.AddWithValue("@id", roomId);
                object result = cmd.ExecuteScalar();
                baglanti.Close();

                if (result != null && result != DBNull.Value)
                {
                    byte[] imageBytes = (byte[])result;
                    using (MemoryStream ms = new MemoryStream(imageBytes)) { pictureBox1.Image = Image.FromStream(ms); }
                }
                else { pictureBox1.Image = null; }
            }
            catch { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }
    }
}