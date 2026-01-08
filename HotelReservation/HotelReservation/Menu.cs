using System;
using System.Windows.Forms;

namespace HotelReservation
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Taymerni ishga tushirish va oyna sarlavhasini sozlash
            timer1.Start();
            this.Text = "Главное меню - Система управления отелем";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // Бронирование tugmasi (Reservation formasi)
        private void btnReservation_Click(object sender, EventArgs e)
        {
            Reservation reservation = new Reservation();
            reservation.ShowDialog();
        }

        // Клиенты tugmasi (Customer formasi)
        private void btnCustomer_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            customer.ShowDialog();
        }

        // Номера tugmasi (Room formasi)
        private void btnRoom_Click(object sender, EventArgs e)
        {
            Room room = new Room();
            room.ShowDialog();
        }

        // Har soniyada vaqt va sanani yangilash
        private void timer1_Tick(object sender, EventArgs e)
        {
            Time.Text = DateTime.Now.ToLongTimeString();
            Date.Text = DateTime.Now.ToLongDateString();
        }
    }
}