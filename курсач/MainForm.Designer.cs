namespace курсач
{
    partial class MainForm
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
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.btnCars = new System.Windows.Forms.Button();
            this.btnClients = new System.Windows.Forms.Button();
            this.btnContracts = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnTheme = new System.Windows.Forms.Button();
            this.btnLang = new System.Windows.Forms.Button();
            this.btnResetData = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.AutoSize = true;
            this.lblUserInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblUserInfo.Location = new System.Drawing.Point(69, 9);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(172, 25);
            this.lblUserInfo.TabIndex = 0;
            this.lblUserInfo.Text = "Пользователь: ...";
            // 
            // btnCars
            // 
            this.btnCars.Location = new System.Drawing.Point(13, 57);
            this.btnCars.Name = "btnCars";
            this.btnCars.Size = new System.Drawing.Size(146, 23);
            this.btnCars.TabIndex = 1;
            this.btnCars.Text = "Автопарк";
            this.btnCars.UseVisualStyleBackColor = true;
            this.btnCars.Click += new System.EventHandler(this.btnCars_Click);
            // 
            // btnClients
            // 
            this.btnClients.Location = new System.Drawing.Point(13, 101);
            this.btnClients.Name = "btnClients";
            this.btnClients.Size = new System.Drawing.Size(146, 23);
            this.btnClients.TabIndex = 2;
            this.btnClients.Text = "Клиенты";
            this.btnClients.UseVisualStyleBackColor = true;
            this.btnClients.Click += new System.EventHandler(this.btnClients_Click);
            // 
            // btnContracts
            // 
            this.btnContracts.Location = new System.Drawing.Point(13, 143);
            this.btnContracts.Name = "btnContracts";
            this.btnContracts.Size = new System.Drawing.Size(146, 23);
            this.btnContracts.TabIndex = 3;
            this.btnContracts.Text = "Договоры аренды";
            this.btnContracts.UseVisualStyleBackColor = true;
            this.btnContracts.Click += new System.EventHandler(this.btnContracts_Click);
            // 
            // btnReports
            // 
            this.btnReports.Location = new System.Drawing.Point(13, 182);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(146, 23);
            this.btnReports.TabIndex = 4;
            this.btnReports.Text = "Отчеты";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(12, 222);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(146, 23);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnTheme
            // 
            this.btnTheme.Location = new System.Drawing.Point(12, 383);
            this.btnTheme.Name = "btnTheme";
            this.btnTheme.Size = new System.Drawing.Size(121, 23);
            this.btnTheme.TabIndex = 6;
            this.btnTheme.Text = "Темная тема";
            this.btnTheme.UseVisualStyleBackColor = true;
            this.btnTheme.Click += new System.EventHandler(this.btnTheme_Click);
            // 
            // btnLang
            // 
            this.btnLang.Location = new System.Drawing.Point(159, 383);
            this.btnLang.Name = "btnLang";
            this.btnLang.Size = new System.Drawing.Size(124, 23);
            this.btnLang.TabIndex = 7;
            this.btnLang.Text = "На беларускую";
            this.btnLang.UseVisualStyleBackColor = true;
            this.btnLang.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnResetData
            // 
            this.btnResetData.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnResetData.Location = new System.Drawing.Point(12, 262);
            this.btnResetData.Name = "btnResetData";
            this.btnResetData.Size = new System.Drawing.Size(146, 46);
            this.btnResetData.TabIndex = 8;
            this.btnResetData.Text = "Сбросить\r\nвсе данные";
            this.btnResetData.UseVisualStyleBackColor = true;
            this.btnResetData.Click += new System.EventHandler(this.btnResetData_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 553);
            this.Controls.Add(this.btnResetData);
            this.Controls.Add(this.btnLang);
            this.Controls.Add(this.btnTheme);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnContracts);
            this.Controls.Add(this.btnClients);
            this.Controls.Add(this.btnCars);
            this.Controls.Add(this.lblUserInfo);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Главное меню - Автопрокат";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnCars;
        private System.Windows.Forms.Button btnClients;
        private System.Windows.Forms.Button btnContracts;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnTheme;
        private System.Windows.Forms.Button btnLang;
        private System.Windows.Forms.Button btnResetData;
    }
}