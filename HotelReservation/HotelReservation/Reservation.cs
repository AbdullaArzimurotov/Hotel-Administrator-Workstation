using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace HotelReservation
{
    public partial class Reservation : Form
    {
        // Bazaga ulanish (Parol: 1213)
        NpgsqlConnection baglanti = new NpgsqlConnection("server=localhost; port=5432; Database=HotelManagementDB; Username=postgres; password=1213");

        public Reservation()
        {
            InitializeComponent();
        }

        // 1. Bronlar ro'yxatini yuklash
        private void btnList_Click(object sender, EventArgs e)
        {
            try
            {
                // Jadvallar va ustunlar kichik harfda
                string sorgu = "SELECT * FROM public.reservations ORDER BY reservationid ASC";
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                // Ustun sarlavhalarini ruschalashtirish
                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns[0].HeaderText = "ID Брони";
                    dataGridView1.Columns[1].HeaderText = "Сумма (руб)";
                    dataGridView1.Columns[2].HeaderText = "ID Клиента";
                    dataGridView1.Columns[3].HeaderText = "ID Номера";
                    dataGridView1.Columns[4].HeaderText = "Дата заезда";
                    dataGridView1.Columns[5].HeaderText = "Дата выезда";
                    dataGridView1.Columns[6].HeaderText = "Статус";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке: " + ex.Message, "Ошибка");
            }
        }

        // 2. Yangi bron qo'shish (Trigger va Xatolardan himoyalangan)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Tekshiruv 1: Bo'sh maydonlar
            if (string.IsNullOrWhiteSpace(textPrice.Text) ||
                string.IsNullOrWhiteSpace(textCustomerID.Text) ||
                string.IsNullOrWhiteSpace(textRoomID.Text))
            {
                MessageBox.Show("Пожалуйста, заполните Цену, ID Клиента и ID Номера!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tekshiruv 2: Raqam kiritilganini tekshirish
            if (!int.TryParse(textPrice.Text, out int totalSum) ||
                !int.TryParse(textCustomerID.Text, out int custId) ||
                !int.TryParse(textRoomID.Text, out int roomId))
            {
                MessageBox.Show("В полях 'Цена', 'ID Клиента' и 'ID Номера' должны быть только цифры!", "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                baglanti.Open();
                string sorgu = "INSERT INTO public.reservations (totalprice, customerid, roomid, checkindate, checkoutdate) VALUES (@p1, @p2, @p3, @p4, @p5)";
                NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@p1", totalSum);
                komut.Parameters.AddWithValue("@p2", custId);
                komut.Parameters.AddWithValue("@p3", roomId);
                komut.Parameters.AddWithValue("@p4", dateTimePickerCheckIn.Value);
                komut.Parameters.AddWithValue("@p5", dateTimePickerCheckOut.Value);

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Бронирование успешно создано! \n\nСтатус номера изменен на 'Занято' (Trigger сработал).", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnList_Click(sender, e);
            }
            catch (PostgresException ex) when (ex.SqlState == "23503") // Mavjud bo'lmagan ID xatosi
            {
                baglanti.Close();
                MessageBox.Show("Ошибка: Указанный ID Клиента или ID Номера не существует в базе!", "Ошибка связей", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
                MessageBox.Show("Ошибка БД: " + ex.Message);
            }
        }

        // 3. Bronni o'chirish
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(TxtReservationID.Text, out int resId))
            {
                MessageBox.Show("Выберите бронь из списка или введите ID Брони!", "Предупреждение");
                return;
            }

            try
            {
                baglanti.Open();
                string sorgu = "DELETE FROM public.reservations WHERE reservationid = @p1";
                NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", resId);
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Запись о бронировании удалена.", "Информация");
                btnList_Click(sender, e);
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
            }
        }

        // 4. Jadvaldan tanlanganda maydonlarni to'ldirish
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                TxtReservationID.Text = row.Cells[0].Value?.ToString() ?? "";
                textPrice.Text = row.Cells[1].Value?.ToString() ?? "";
                textCustomerID.Text = row.Cells[2].Value?.ToString() ?? "";
                textRoomID.Text = row.Cells[3].Value?.ToString() ?? "";

                if (DateTime.TryParse(row.Cells[4].Value?.ToString(), out DateTime cin))
                    dateTimePickerCheckIn.Value = cin;

                if (DateTime.TryParse(row.Cells[5].Value?.ToString(), out DateTime cout))
                    dateTimePickerCheckOut.Value = cout;
            }
        }
    }
}