namespace HotelReservation
{
    partial class Room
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
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnList = new System.Windows.Forms.Button();
            this.btnSelectImage = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.textRoomID = new System.Windows.Forms.TextBox();
            this.textCapacity = new System.Windows.Forms.TextBox();
            this.textRoomType = new System.Windows.Forms.TextBox();
            this.textPrice = new System.Windows.Forms.TextBox();
            this.textSituation = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(561, 350);
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // Buttons
            // 
            this.btnList.Location = new System.Drawing.Point(585, 12);
            this.btnList.Size = new System.Drawing.Size(200, 30);
            this.btnList.Text = "Список номеров";
            this.btnList.Click += new System.EventHandler(this.btnList_Click);

            this.btnAdd.Location = new System.Drawing.Point(585, 48);
            this.btnAdd.Size = new System.Drawing.Size(200, 30);
            this.btnAdd.Text = "Добавить номер";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnDelete.Location = new System.Drawing.Point(585, 84);
            this.btnDelete.Size = new System.Drawing.Size(200, 30);
            this.btnDelete.Text = "Удалить номер";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnSelectImage.Location = new System.Drawing.Point(585, 120);
            this.btnSelectImage.Size = new System.Drawing.Size(200, 30);
            this.btnSelectImage.Text = "Выбрать фото";
            this.btnSelectImage.Click += new System.EventHandler(this.btnSelectImage_Click);
            // 
            // PictureBox
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(585, 330);
            this.pictureBox1.Size = new System.Drawing.Size(200, 130);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            // 
            // Labels and TextBoxes
            // 
            this.label1.Text = "№ Номера:"; this.label1.Location = new System.Drawing.Point(585, 170);
            this.textRoomID.Location = new System.Drawing.Point(690, 167); this.textRoomID.Size = new System.Drawing.Size(95, 27);

            this.label2.Text = "Мест:"; this.label2.Location = new System.Drawing.Point(585, 200);
            this.textCapacity.Location = new System.Drawing.Point(690, 197); this.textCapacity.Size = new System.Drawing.Size(95, 27);

            this.label3.Text = "Тип (ID):"; this.label3.Location = new System.Drawing.Point(585, 230);
            this.textRoomType.Location = new System.Drawing.Point(690, 227); this.textRoomType.Size = new System.Drawing.Size(95, 27);

            this.label4.Text = "Цена:"; this.label4.Location = new System.Drawing.Point(585, 260);
            this.textPrice.Location = new System.Drawing.Point(690, 257); this.textPrice.Size = new System.Drawing.Size(95, 27);

            this.label5.Text = "Свободен:"; this.label5.Location = new System.Drawing.Point(585, 290);
            this.textSituation.Location = new System.Drawing.Point(690, 287); this.textSituation.Size = new System.Drawing.Size(95, 27);
            this.textSituation.Text = "true";
            // 
            // Room Form
            // 
            this.ClientSize = new System.Drawing.Size(810, 480);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnSelectImage);
            this.Controls.Add(this.btnList);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textRoomID);
            this.Controls.Add(this.textCapacity);
            this.Controls.Add(this.textRoomType);
            this.Controls.Add(this.textPrice);
            this.Controls.Add(this.textSituation);
            this.Text = "Управление номерами";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnList;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox textRoomID;
        private System.Windows.Forms.TextBox textCapacity;
        private System.Windows.Forms.TextBox textRoomType;
        private System.Windows.Forms.TextBox textPrice;
        private System.Windows.Forms.TextBox textSituation;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}