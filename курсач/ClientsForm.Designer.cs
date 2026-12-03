namespace курсач
{
    partial class ClientsForm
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
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtPassport = new System.Windows.Forms.TextBox();
            this.txtLicense = new System.Windows.Forms.TextBox();
            this.txtExp = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvClients = new System.Windows.Forms.DataGridView();
            this.btnSortByName = new System.Windows.Forms.Button();
            this.btnSortByExp = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSortByAge = new System.Windows.Forms.Button();
            this.btnExportClients = new System.Windows.Forms.Button();
            this.btnEditClient = new System.Windows.Forms.Button();
            this.btnSaveEditClient = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).BeginInit();
            this.SuspendLayout();
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(13, 25);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(179, 22);
            this.txtFullName.TabIndex = 0;
            this.txtFullName.Text = "ФИО";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(13, 67);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(179, 22);
            this.txtPhone.TabIndex = 1;
            this.txtPhone.Text = "Телефон";
            // 
            // txtPassport
            // 
            this.txtPassport.Location = new System.Drawing.Point(13, 110);
            this.txtPassport.Name = "txtPassport";
            this.txtPassport.Size = new System.Drawing.Size(179, 22);
            this.txtPassport.TabIndex = 2;
            this.txtPassport.Text = "Паспорт";
            // 
            // txtLicense
            // 
            this.txtLicense.Location = new System.Drawing.Point(13, 156);
            this.txtLicense.Name = "txtLicense";
            this.txtLicense.Size = new System.Drawing.Size(179, 22);
            this.txtLicense.TabIndex = 3;
            this.txtLicense.Text = "Вод. удостоверение";
            // 
            // txtExp
            // 
            this.txtExp.Location = new System.Drawing.Point(13, 202);
            this.txtExp.Name = "txtExp";
            this.txtExp.Size = new System.Drawing.Size(179, 22);
            this.txtExp.TabIndex = 4;
            this.txtExp.Text = "Стаж";
            // 
            // txtAge
            // 
            this.txtAge.Location = new System.Drawing.Point(13, 247);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(179, 22);
            this.txtAge.TabIndex = 5;
            this.txtAge.Text = "Возраст";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 289);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(98, 23);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(133, 289);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(106, 23);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // dgvClients
            // 
            this.dgvClients.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClients.Location = new System.Drawing.Point(245, 12);
            this.dgvClients.Name = "dgvClients";
            this.dgvClients.RowHeadersWidth = 51;
            this.dgvClients.RowTemplate.Height = 24;
            this.dgvClients.Size = new System.Drawing.Size(1001, 545);
            this.dgvClients.TabIndex = 8;
            // 
            // btnSortByName
            // 
            this.btnSortByName.Location = new System.Drawing.Point(12, 442);
            this.btnSortByName.Name = "btnSortByName";
            this.btnSortByName.Size = new System.Drawing.Size(189, 23);
            this.btnSortByName.TabIndex = 9;
            this.btnSortByName.Text = "Сортировать по ФИО";
            this.btnSortByName.UseVisualStyleBackColor = true;
            this.btnSortByName.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSortByExp
            // 
            this.btnSortByExp.Location = new System.Drawing.Point(13, 478);
            this.btnSortByExp.Name = "btnSortByExp";
            this.btnSortByExp.Size = new System.Drawing.Size(188, 23);
            this.btnSortByExp.TabIndex = 10;
            this.btnSortByExp.Text = "Сортировать по стажу";
            this.btnSortByExp.UseVisualStyleBackColor = true;
            this.btnSortByExp.Click += new System.EventHandler(this.btnSortByExp_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(8, 407);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 22);
            this.label1.TabIndex = 11;
            this.label1.Text = "Сортировка:";
            // 
            // btnSortByAge
            // 
            this.btnSortByAge.Location = new System.Drawing.Point(12, 516);
            this.btnSortByAge.Name = "btnSortByAge";
            this.btnSortByAge.Size = new System.Drawing.Size(189, 23);
            this.btnSortByAge.TabIndex = 12;
            this.btnSortByAge.Text = "Сортировать по возрасту";
            this.btnSortByAge.UseVisualStyleBackColor = true;
            this.btnSortByAge.Click += new System.EventHandler(this.btnSortByAge_Click);
            // 
            // btnExportClients
            // 
            this.btnExportClients.Location = new System.Drawing.Point(13, 564);
            this.btnExportClients.Name = "btnExportClients";
            this.btnExportClients.Size = new System.Drawing.Size(188, 23);
            this.btnExportClients.TabIndex = 13;
            this.btnExportClients.Text = "Экспорт в Excel";
            this.btnExportClients.UseVisualStyleBackColor = true;
            this.btnExportClients.Click += new System.EventHandler(this.btnExportClients_Click);
            // 
            // btnEditClient
            // 
            this.btnEditClient.Location = new System.Drawing.Point(12, 329);
            this.btnEditClient.Name = "btnEditClient";
            this.btnEditClient.Size = new System.Drawing.Size(189, 23);
            this.btnEditClient.TabIndex = 14;
            this.btnEditClient.Text = "Редактировать";
            this.btnEditClient.UseVisualStyleBackColor = true;
            this.btnEditClient.Click += new System.EventHandler(this.btnEditClient_Click);
            // 
            // btnSaveEditClient
            // 
            this.btnSaveEditClient.Enabled = false;
            this.btnSaveEditClient.Location = new System.Drawing.Point(13, 370);
            this.btnSaveEditClient.Name = "btnSaveEditClient";
            this.btnSaveEditClient.Size = new System.Drawing.Size(188, 23);
            this.btnSaveEditClient.TabIndex = 15;
            this.btnSaveEditClient.Text = "Сохранить изменения";
            this.btnSaveEditClient.UseVisualStyleBackColor = true;
            this.btnSaveEditClient.Click += new System.EventHandler(this.btnSaveEditClient_Click);
            // 
            // ClientsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1272, 614);
            this.Controls.Add(this.btnSaveEditClient);
            this.Controls.Add(this.btnEditClient);
            this.Controls.Add(this.btnExportClients);
            this.Controls.Add(this.btnSortByAge);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSortByExp);
            this.Controls.Add(this.btnSortByName);
            this.Controls.Add(this.dgvClients);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtAge);
            this.Controls.Add(this.txtExp);
            this.Controls.Add(this.txtLicense);
            this.Controls.Add(this.txtPassport);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtFullName);
            this.Name = "ClientsForm";
            this.Text = "ClientsForm";
            this.Load += new System.EventHandler(this.ClientsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtPassport;
        private System.Windows.Forms.TextBox txtLicense;
        private System.Windows.Forms.TextBox txtExp;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvClients;
        private System.Windows.Forms.Button btnSortByName;
        private System.Windows.Forms.Button btnSortByExp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSortByAge;
        private System.Windows.Forms.Button btnExportClients;
        private System.Windows.Forms.Button btnEditClient;
        private System.Windows.Forms.Button btnSaveEditClient;
    }
}