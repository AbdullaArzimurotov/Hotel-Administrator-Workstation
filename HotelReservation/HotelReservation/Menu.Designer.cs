namespace HotelReservation
{
    partial class Menu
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
            components = new System.ComponentModel.Container();
            btnReservation = new Button();
            btnCustomer = new Button();
            Time = new Label();
            Date = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnRoom = new Button();
            SuspendLayout();
            // 
            // btnReservation
            // 
            btnReservation.Location = new Point(50, 117);
            btnReservation.Name = "btnReservation";
            btnReservation.Size = new Size(120, 40);
            btnReservation.TabIndex = 1;
            btnReservation.Text = "Бронирование";
            btnReservation.UseVisualStyleBackColor = true;
            btnReservation.Click += btnReservation_Click;
            // 
            // btnCustomer
            // 
            btnCustomer.Location = new Point(196, 117);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(120, 40);
            btnCustomer.TabIndex = 2;
            btnCustomer.Text = "Клиенты";
            btnCustomer.UseVisualStyleBackColor = true;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // Time
            // 
            Time.AutoSize = true;
            Time.Location = new Point(80, 185);
            Time.Name = "Time";
            Time.Size = new Size(54, 20);
            Time.TabIndex = 4;
            Time.Text = "Время";
            // 
            // Date
            // 
            Date.AutoSize = true;
            Date.Location = new Point(340, 185);
            Date.Name = "Date";
            Date.Size = new Size(41, 20);
            Date.TabIndex = 5;
            Date.Text = "Дата";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(30, 30);
            label1.Name = "label1";
            label1.Size = new Size(505, 41);
            label1.TabIndex = 6;
            label1.Text = "СИСТЕМА УПРАВЛЕНИЯ ОТЕЛЕМ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 185);
            label2.Name = "label2";
            label2.Size = new Size(57, 20);
            label2.TabIndex = 7;
            label2.Text = "Время:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(290, 185);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 9;
            label3.Text = "Дата:";
            // 
            // btnRoom
            // 
            btnRoom.Location = new Point(342, 117);
            btnRoom.Name = "btnRoom";
            btnRoom.Size = new Size(120, 40);
            btnRoom.TabIndex = 11;
            btnRoom.Text = "Номера";
            btnRoom.UseVisualStyleBackColor = true;
            btnRoom.Click += btnRoom_Click;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(550, 230);
            Controls.Add(btnRoom);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Date);
            Controls.Add(Time);
            Controls.Add(btnCustomer);
            Controls.Add(btnReservation);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Menu";
            Text = "Меню";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Button btnReservation;
        private System.Windows.Forms.Button btnCustomer;
        private System.Windows.Forms.Label Time;
        private System.Windows.Forms.Label Date;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnRoom;
    }
}