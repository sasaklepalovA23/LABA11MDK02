namespace LABA11MDK02
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtDestination = new System.Windows.Forms.TextBox();
            this.txtNumber = new System.Windows.Forms.TextBox();
            this.txtTime = new System.Windows.Forms.TextBox();
            this.txtFind = new System.Windows.Forms.TextBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnSortNum = new System.Windows.Forms.Button();
            this.btnSortDest = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.listBoxTrains = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // txtDestination
            // 
            this.txtDestination.BackColor = System.Drawing.Color.HotPink;
            this.txtDestination.Location = new System.Drawing.Point(58, 236);
            this.txtDestination.Name = "txtDestination";
            this.txtDestination.Size = new System.Drawing.Size(173, 22);
            this.txtDestination.TabIndex = 0;
            this.txtDestination.Text = "Пункт назначения";
            // 
            // txtNumber
            // 
            this.txtNumber.BackColor = System.Drawing.Color.HotPink;
            this.txtNumber.Location = new System.Drawing.Point(58, 98);
            this.txtNumber.Name = "txtNumber";
            this.txtNumber.Size = new System.Drawing.Size(173, 22);
            this.txtNumber.TabIndex = 0;
            this.txtNumber.Text = "Номер поезда";
            // 
            // txtTime
            // 
            this.txtTime.BackColor = System.Drawing.Color.HotPink;
            this.txtTime.Location = new System.Drawing.Point(58, 169);
            this.txtTime.Name = "txtTime";
            this.txtTime.Size = new System.Drawing.Size(173, 22);
            this.txtTime.TabIndex = 0;
            this.txtTime.Text = "Время";
            // 
            // txtFind
            // 
            this.txtFind.BackColor = System.Drawing.Color.HotPink;
            this.txtFind.Location = new System.Drawing.Point(42, 31);
            this.txtFind.Name = "txtFind";
            this.txtFind.Size = new System.Drawing.Size(100, 22);
            this.txtFind.TabIndex = 0;
            this.txtFind.Text = "Поиск";
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.DeepPink;
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCreate.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.btnCreate.Location = new System.Drawing.Point(69, 385);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(100, 55);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "Создать";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnSortNum
            // 
            this.btnSortNum.BackColor = System.Drawing.Color.DeepPink;
            this.btnSortNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSortNum.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.btnSortNum.Location = new System.Drawing.Point(390, 30);
            this.btnSortNum.Name = "btnSortNum";
            this.btnSortNum.Size = new System.Drawing.Size(146, 71);
            this.btnSortNum.TabIndex = 1;
            this.btnSortNum.Text = "Сортировка по №";
            this.btnSortNum.UseVisualStyleBackColor = false;
            this.btnSortNum.Click += new System.EventHandler(this.btnSortNum_Click);
            // 
            // btnSortDest
            // 
            this.btnSortDest.BackColor = System.Drawing.Color.DeepPink;
            this.btnSortDest.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSortDest.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.btnSortDest.Location = new System.Drawing.Point(390, 187);
            this.btnSortDest.Name = "btnSortDest";
            this.btnSortDest.Size = new System.Drawing.Size(146, 71);
            this.btnSortDest.TabIndex = 1;
            this.btnSortDest.Text = "Сортировка по пункту назначения";
            this.btnSortDest.UseVisualStyleBackColor = false;
            this.btnSortDest.Click += new System.EventHandler(this.btnSortDest_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.DeepPink;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSearch.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.btnSearch.Location = new System.Drawing.Point(341, 385);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(105, 53);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Найти";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.DeepPink;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSave.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.btnSave.Location = new System.Drawing.Point(473, 385);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(126, 53);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.DeepPink;
            this.btnLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnLoad.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.btnLoad.Location = new System.Drawing.Point(624, 385);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(117, 53);
            this.btnLoad.TabIndex = 1;
            this.btnLoad.Text = "Загрузить";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.DeepPink;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClear.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.btnClear.Location = new System.Drawing.Point(206, 385);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(115, 53);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // listBoxTrains
            // 
            this.listBoxTrains.BackColor = System.Drawing.Color.HotPink;
            this.listBoxTrains.FormattingEnabled = true;
            this.listBoxTrains.ItemHeight = 16;
            this.listBoxTrains.Location = new System.Drawing.Point(542, 30);
            this.listBoxTrains.Name = "listBoxTrains";
            this.listBoxTrains.Size = new System.Drawing.Size(246, 228);
            this.listBoxTrains.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.listBoxTrains);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnSortDest);
            this.Controls.Add(this.btnSortNum);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.txtFind);
            this.Controls.Add(this.txtTime);
            this.Controls.Add(this.txtNumber);
            this.Controls.Add(this.txtDestination);
            this.Name = "Form1";
            this.Text = "КЛЕПАЛОВА ИС24";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtDestination;
        private System.Windows.Forms.TextBox txtNumber;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.TextBox txtFind;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnSortNum;
        private System.Windows.Forms.Button btnSortDest;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ListBox listBoxTrains;
    }
}

