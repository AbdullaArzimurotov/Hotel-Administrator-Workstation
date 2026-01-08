namespace HotelReservation
{
    partial class Reservation
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnList = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.textPrice = new System.Windows.Forms.TextBox();
            this.textCustomerID = new System.Windows.Forms.TextBox();
            this.textRoomID = new System.Windows.Forms.TextBox();
            this.TxtReservationID = new System.Windows.Forms.TextBox();
            this.dateTimePickerCheckIn = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerCheckOut = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(780, 370);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // btnList
            // 
            this.btnList.Location = new System.Drawing.Point(810, 12);
            this.btnList.Size = new System.Drawing.Size(320, 30);
            this.btnList.Text = "Список бронирований";
            this.btnList.Click += new System.EventHandler(this.btnList_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(810, 48);
            this.btnAdd.Size = new System.Drawing.Size(320, 30);
            this.btnAdd.Text = "Создать бронь";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(810, 84);
            this.btnDelete.Size = new System.Drawing.Size(320, 30);
            this.btnDelete.Text = "Удалить бронь";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // Labels
            // 
            this.label1.Text = "Цена (всего):"; this.label1.Location = new System.Drawing.Point(810, 140);
            this.label5.Text = "ID Клиента:"; this.label5.Location = new System.Drawing.Point(810, 175);
            this.label6.Text = "ID Номера:"; this.label6.Location = new System.Drawing.Point(810, 210);
            this.label3.Text = "Дата заезда:"; this.label3.Location = new System.Drawing.Point(810, 245);
            this.label4.Text = "Дата выезда:"; this.label4.Location = new System.Drawing.Point(810, 280);
            this.label2.Text = "ID Брони (для уд.):"; this.label2.Location = new System.Drawing.Point(810, 325);
            // 
            // Inputs
            // 
            this.textPrice.Location = new System.Drawing.Point(920, 137); this.textPrice.Size = new System.Drawing.Size(210, 27);
            this.textCustomerID.Location = new System.Drawing.Point(920, 172); this.textCustomerID.Size = new System.Drawing.Size(210, 27);
            this.textRoomID.Location = new System.Drawing.Point(920, 207); this.textRoomID.Size = new System.Drawing.Size(210, 27);
            this.dateTimePickerCheckIn.Location = new System.Drawing.Point(920, 242); this.dateTimePickerCheckIn.Size = new System.Drawing.Size(210, 27);
            this.dateTimePickerCheckOut.Location = new System.Drawing.Point(920, 277); this.dateTimePickerCheckOut.Size = new System.Drawing.Size(210, 27);
            this.TxtReservationID.Location = new System.Drawing.Point(920, 322); this.TxtReservationID.Size = new System.Drawing.Size(210, 27);
            // 
            // Reservation Form Settings
            // 
            this.ClientSize = new System.Drawing.Size(1150, 420);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnList);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.textPrice);
            this.Controls.Add(this.textCustomerID);
            this.Controls.Add(this.textRoomID);
            this.Controls.Add(this.TxtReservationID);
            this.Controls.Add(this.dateTimePickerCheckIn);
            this.Controls.Add(this.dateTimePickerCheckOut);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Text = "Управление бронированием";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnList;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox textPrice;
        private System.Windows.Forms.TextBox textCustomerID;
        private System.Windows.Forms.TextBox textRoomID;
        private System.Windows.Forms.TextBox TxtReservationID;
        private System.Windows.Forms.DateTimePicker dateTimePickerCheckIn;
        private System.Windows.Forms.DateTimePicker dateTimePickerCheckOut;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}