using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace HotelReservation
{
    public partial class Customer : Form
    {
        NpgsqlConnection baglanti = new NpgsqlConnection("server=localhost; port=5432; Database=HotelManagementDB; Username=postgres; password=1213");

        public Customer()
        {
            InitializeComponent();
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            try
            {
                string sorgu = "SELECT * FROM public.customers ORDER BY customerid ASC";
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                dataGridView1.Columns[0].HeaderText = "ID Клиента";
                dataGridView1.Columns[1].HeaderText = "Имя";
                dataGridView1.Columns[2].HeaderText = "Фамилия";
                dataGridView1.Columns[3].HeaderText = "Email";
                dataGridView1.Columns[4].HeaderText = "Телефон";
                dataGridView1.Columns[5].HeaderText = "Адрес";
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        // 1. Yangi mijoz qo'shishda xatolikni oldini olish
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Tekshiruv: Maydonlar bo'sh emasligini tekshirish
            if (string.IsNullOrWhiteSpace(textCustomerID.Text) || string.IsNullOrWhiteSpace(textPhoneNumber.Text))
            {
                MessageBox.Show("Пожалуйста, заполните ID и Номер телефона!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tekshiruv: ID va Telefon faqat raqam ekanligini tekshirish
            if (!int.TryParse(textCustomerID.Text, out int customerId) || !long.TryParse(textPhoneNumber.Text, out long phoneNum))
            {
                MessageBox.Show("ID и Телефон должны содержать только цифры!", "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                baglanti.Open();
                NpgsqlCommand komut = new NpgsqlCommand("CALL add_customer_sp(@p1, @p2, @p3, @p4, @p5, @p6)", baglanti);
                komut.Parameters.AddWithValue("@p1", customerId);
                komut.Parameters.AddWithValue("@p2", textName.Text);
                komut.Parameters.AddWithValue("@p3", textLastName.Text);
                komut.Parameters.AddWithValue("@p4", textEmail.Text);
                komut.Parameters.AddWithValue("@p5", phoneNum);
                komut.Parameters.AddWithValue("@p6", textAddress.Text);

                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Клиент успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnList_Click(sender, e);
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
                MessageBox.Show("Ошибка БД: " + ex.Message);
            }
        }

        // 2. Yangilashda xatolikni oldini olish
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textCustomerID.Text))
            {
                MessageBox.Show("Выберите клиента из списка или введите ID!", "Предупреждение");
                return;
            }

            if (!int.TryParse(textCustomerID.Text, out int id) || !long.TryParse(textPhoneNumber.Text, out long ph))
            {
                MessageBox.Show("Ошибка в числовых полях!", "Ошибка");
                return;
            }

            try
            {
                baglanti.Open();
                string sorgu = "UPDATE public.customers SET name=@p2, lastname=@p3, email=@p4, phonenumber=@p5, address=@p6 WHERE customerid=@p1";
                NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", id);
                komut.Parameters.AddWithValue("@p2", textName.Text);
                komut.Parameters.AddWithValue("@p3", textLastName.Text);
                komut.Parameters.AddWithValue("@p4", textEmail.Text);
                komut.Parameters.AddWithValue("@p5", ph);
                komut.Parameters.AddWithValue("@p6", textAddress.Text);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Данные обновлены!");
                btnList_Click(sender, e);
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textCustomerID.Text, out int id)) return;
            try
            {
                baglanti.Open();
                NpgsqlCommand komut = new NpgsqlCommand("DELETE FROM public.customers WHERE customerid=@p1", baglanti);
                komut.Parameters.AddWithValue("@p1", id);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Клиент удален.");
                btnList_Click(sender, e);
            }
            catch (Exception ex) { if (baglanti.State == ConnectionState.Open) baglanti.Close(); MessageBox.Show(ex.Message); }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string sorgu = "SELECT * FROM public.customers WHERE name ILIKE @p1";
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(sorgu, baglanti);
                da.SelectCommand.Parameters.AddWithValue("@p1", "%" + textName.Text + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Ошибка поиска: " + ex.Message); }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textCustomerID.Text = row.Cells[0].Value?.ToString();
                textName.Text = row.Cells[1].Value?.ToString();
                textLastName.Text = row.Cells[2].Value?.ToString();
                textEmail.Text = row.Cells[3].Value?.ToString();
                textPhoneNumber.Text = row.Cells[4].Value?.ToString();
                textAddress.Text = row.Cells[5].Value?.ToString();
            }
        }
    }
}