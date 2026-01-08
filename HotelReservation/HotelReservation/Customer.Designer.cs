namespace HotelReservation
{
    partial class Customer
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
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.textEmail = new System.Windows.Forms.TextBox();
            this.textLastName = new System.Windows.Forms.TextBox();
            this.textName = new System.Windows.Forms.TextBox();
            this.textCustomerID = new System.Windows.Forms.TextBox();
            this.textAddress = new System.Windows.Forms.TextBox();
            this.textPhoneNumber = new System.Windows.Forms.TextBox();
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
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 29;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(696, 367);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // btnList
            // 
            this.btnList.Location = new System.Drawing.Point(714, 12);
            this.btnList.Name = "btnList";
            this.btnList.Size = new System.Drawing.Size(253, 30);
            this.btnList.TabIndex = 1;
            this.btnList.Text = "Список клиентов";
            this.btnList.Click += new System.EventHandler(this.btnList_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(714, 47);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(253, 30);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Добавить клиента";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(714, 82);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(253, 30);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Удалить клиента";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(714, 117);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(253, 30);
            this.btnUpdate.TabIndex = 4;
            this.btnUpdate.Text = "Обновить данные";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(714, 152);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(253, 30);
            this.btnSearch.TabIndex = 5;
            this.btnSearch.Text = "Поиск по имени";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // Labels
            // 
            this.label1.Location = new System.Drawing.Point(714, 191);
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.Text = "ID Клиента:";
            this.label2.Location = new System.Drawing.Point(714, 221);
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.Text = "Имя:";
            this.label3.Location = new System.Drawing.Point(714, 251);
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.Text = "Фамилия:";
            this.label4.Location = new System.Drawing.Point(714, 281);
            this.label4.Size = new System.Drawing.Size(100, 23);
            this.label4.Text = "Email:";
            this.label5.Location = new System.Drawing.Point(714, 311);
            this.label5.Size = new System.Drawing.Size(100, 23);
            this.label5.Text = "Телефон:";
            this.label6.Location = new System.Drawing.Point(714, 341);
            this.label6.Size = new System.Drawing.Size(100, 23);
            this.label6.Text = "Адрес:";
            // 
            // TextBoxes
            // 
            this.textCustomerID.Location = new System.Drawing.Point(830, 188);
            this.textCustomerID.Size = new System.Drawing.Size(125, 27);
            this.textName.Location = new System.Drawing.Point(830, 218);
            this.textName.Size = new System.Drawing.Size(125, 27);
            this.textLastName.Location = new System.Drawing.Point(830, 248);
            this.textLastName.Size = new System.Drawing.Size(125, 27);
            this.textEmail.Location = new System.Drawing.Point(830, 278);
            this.textEmail.Size = new System.Drawing.Size(125, 27);
            this.textPhoneNumber.Location = new System.Drawing.Point(830, 308);
            this.textPhoneNumber.Size = new System.Drawing.Size(125, 27);
            this.textAddress.Location = new System.Drawing.Point(830, 338);
            this.textAddress.Size = new System.Drawing.Size(125, 27);
            // 
            // Customer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 400);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnList);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textCustomerID);
            this.Controls.Add(this.textName);
            this.Controls.Add(this.textLastName);
            this.Controls.Add(this.textEmail);
            this.Controls.Add(this.textPhoneNumber);
            this.Controls.Add(this.textAddress);
            this.Name = "Customer";
            this.Text = "Управление клиентами";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnList;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox textEmail;
        private System.Windows.Forms.TextBox textLastName;
        private System.Windows.Forms.TextBox textName;
        private System.Windows.Forms.TextBox textCustomerID;
        private System.Windows.Forms.TextBox textAddress;
        private System.Windows.Forms.TextBox textPhoneNumber;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}