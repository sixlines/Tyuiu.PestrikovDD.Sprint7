namespace Tyuiu.PestrikovDD.Sprint7
{
    partial class FormMain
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

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            fileToolStripMenuItem_PDD = new ToolStripMenuItem();
            menuOpen_PDD = new ToolStripMenuItem();
            menuSave_PDD = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            menuExit_PDD = new ToolStripMenuItem();
            productsToolStripMenuItem_PDD = new ToolStripMenuItem();
            menuAdd_PDD = new ToolStripMenuItem();
            menuEdit_PDD = new ToolStripMenuItem();
            menuDelete_PDD = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            menuSearch_PDD = new ToolStripMenuItem();
            menuSort_PDD = new ToolStripMenuItem();
            statsToolStripMenuItem_PDD = new ToolStripMenuItem();
            menuStats_PDD = new ToolStripMenuItem();
            helpToolStripMenuItem_PDD = new ToolStripMenuItem();
            menuAbout_PDD = new ToolStripMenuItem();
            menuGuide_PDD = new ToolStripMenuItem();
            toolStrip = new ToolStrip();
            btnOpen_PDD = new ToolStripButton();
            btnSave_PDD = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            btnAdd_PDD = new ToolStripButton();
            btnEdit_PDD = new ToolStripButton();
            btnDelete_PDD = new ToolStripButton();
            toolStripSeparator4 = new ToolStripSeparator();
            btnSearch_PDD = new ToolStripButton();
            btnSort_PDD = new ToolStripButton();
            toolStripSeparator5 = new ToolStripSeparator();
            btnStats_PDD = new ToolStripButton();
            dataGridViewProducts_PDD = new DataGridView();
            colCode = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colDesc = new DataGridViewTextBoxColumn();
            statusStrip = new StatusStrip();
            statusLabelInfo = new ToolStripStatusLabel();
            statusLabelStats = new ToolStripStatusLabel();
            menuStrip.SuspendLayout();
            toolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts_PDD).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.BackColor = SystemColors.Control;
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem_PDD, productsToolStripMenuItem_PDD, statsToolStripMenuItem_PDD, helpToolStripMenuItem_PDD });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(8, 3, 0, 3);
            menuStrip.Size = new Size(1333, 30);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem_PDD
            // 
            fileToolStripMenuItem_PDD.DropDownItems.AddRange(new ToolStripItem[] { menuOpen_PDD, menuSave_PDD, toolStripSeparator1, menuExit_PDD });
            fileToolStripMenuItem_PDD.Name = "fileToolStripMenuItem_PDD";
            fileToolStripMenuItem_PDD.Size = new Size(59, 24);
            fileToolStripMenuItem_PDD.Text = "Файл";
            // 
            // menuOpen_PDD
            // 
            menuOpen_PDD.Name = "menuOpen_PDD";
            menuOpen_PDD.ShortcutKeys = Keys.Control | Keys.O;
            menuOpen_PDD.Size = new Size(246, 26);
            menuOpen_PDD.Text = "Открыть CSV";
            menuOpen_PDD.Click += MenuOpen_Click;
            // 
            // menuSave_PDD
            // 
            menuSave_PDD.Name = "menuSave_PDD";
            menuSave_PDD.ShortcutKeys = Keys.Control | Keys.S;
            menuSave_PDD.Size = new Size(246, 26);
            menuSave_PDD.Text = "Сохранить CSV";
            menuSave_PDD.Click += MenuSave_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(243, 6);
            // 
            // menuExit_PDD
            // 
            menuExit_PDD.Name = "menuExit_PDD";
            menuExit_PDD.ShortcutKeys = Keys.Alt | Keys.F4;
            menuExit_PDD.Size = new Size(246, 26);
            menuExit_PDD.Text = "Выход";
            menuExit_PDD.Click += MenuExit_Click;
            // 
            // productsToolStripMenuItem_PDD
            // 
            productsToolStripMenuItem_PDD.DropDownItems.AddRange(new ToolStripItem[] { menuAdd_PDD, menuEdit_PDD, menuDelete_PDD, toolStripSeparator2, menuSearch_PDD, menuSort_PDD });
            productsToolStripMenuItem_PDD.Name = "productsToolStripMenuItem_PDD";
            productsToolStripMenuItem_PDD.Size = new Size(76, 24);
            productsToolStripMenuItem_PDD.Text = "Товары";
            // 
            // menuAdd_PDD
            // 
            menuAdd_PDD.Name = "menuAdd_PDD";
            menuAdd_PDD.ShortcutKeys = Keys.Control | Keys.N;
            menuAdd_PDD.Size = new Size(256, 26);
            menuAdd_PDD.Text = "Добавить товар";
            menuAdd_PDD.Click += MenuAdd_Click;
            // 
            // menuEdit_PDD
            // 
            menuEdit_PDD.Name = "menuEdit_PDD";
            menuEdit_PDD.ShortcutKeys = Keys.Control | Keys.E;
            menuEdit_PDD.Size = new Size(256, 26);
            menuEdit_PDD.Text = "Редактировать";
            menuEdit_PDD.Click += MenuEdit_Click;
            // 
            // menuDelete_PDD
            // 
            menuDelete_PDD.Name = "menuDelete_PDD";
            menuDelete_PDD.ShortcutKeys = Keys.Delete;
            menuDelete_PDD.Size = new Size(256, 26);
            menuDelete_PDD.Text = "Удалить";
            menuDelete_PDD.Click += MenuDelete_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(253, 6);
            // 
            // menuSearch_PDD
            // 
            menuSearch_PDD.Name = "menuSearch_PDD";
            menuSearch_PDD.ShortcutKeys = Keys.Control | Keys.F;
            menuSearch_PDD.Size = new Size(256, 26);
            menuSearch_PDD.Text = "Поиск";
            menuSearch_PDD.Click += MenuSearch_Click;
            // 
            // menuSort_PDD
            // 
            menuSort_PDD.Name = "menuSort_PDD";
            menuSort_PDD.ShortcutKeys = Keys.Control | Keys.T;
            menuSort_PDD.Size = new Size(256, 26);
            menuSort_PDD.Text = "Сортировка";
            menuSort_PDD.Click += MenuSort_Click;
            // 
            // statsToolStripMenuItem_PDD
            // 
            statsToolStripMenuItem_PDD.DropDownItems.AddRange(new ToolStripItem[] { menuStats_PDD });
            statsToolStripMenuItem_PDD.Name = "statsToolStripMenuItem_PDD";
            statsToolStripMenuItem_PDD.Size = new Size(98, 24);
            statsToolStripMenuItem_PDD.Text = "Статистика";
            // 
            // menuStats_PDD
            // 
            menuStats_PDD.Name = "menuStats_PDD";
            menuStats_PDD.ShortcutKeys = Keys.Control | Keys.I;
            menuStats_PDD.Size = new Size(213, 26);
            menuStats_PDD.Text = "Статистика";
            menuStats_PDD.Click += MenuStats_Click;
            // 
            // helpToolStripMenuItem_PDD
            // 
            helpToolStripMenuItem_PDD.DropDownItems.AddRange(new ToolStripItem[] { menuAbout_PDD, menuGuide_PDD });
            helpToolStripMenuItem_PDD.Name = "helpToolStripMenuItem_PDD";
            helpToolStripMenuItem_PDD.Size = new Size(81, 24);
            helpToolStripMenuItem_PDD.Text = "Справка";
            // 
            // menuAbout_PDD
            // 
            menuAbout_PDD.Name = "menuAbout_PDD";
            menuAbout_PDD.ShortcutKeys = Keys.F1;
            menuAbout_PDD.Size = new Size(211, 26);
            menuAbout_PDD.Text = "О программе";
            menuAbout_PDD.Click += MenuAbout_Click;
            // 
            // menuGuide_PDD
            // 
            menuGuide_PDD.Name = "menuGuide_PDD";
            menuGuide_PDD.Size = new Size(211, 26);
            menuGuide_PDD.Text = "Руководство";
            menuGuide_PDD.Click += MenuGuide_Click;
            // 
            // toolStrip
            // 
            toolStrip.ImageScalingSize = new Size(20, 20);
            toolStrip.Items.AddRange(new ToolStripItem[] { btnOpen_PDD, btnSave_PDD, toolStripSeparator3, btnAdd_PDD, btnEdit_PDD, btnDelete_PDD, toolStripSeparator4, btnSearch_PDD, btnSort_PDD, toolStripSeparator5, btnStats_PDD });
            toolStrip.Location = new Point(0, 30);
            toolStrip.Name = "toolStrip";
            toolStrip.Size = new Size(1333, 27);
            toolStrip.TabIndex = 1;
            toolStrip.Text = "toolStrip1";
            // 
            // btnOpen_PDD
            // 
            btnOpen_PDD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnOpen_PDD.Name = "btnOpen_PDD";
            btnOpen_PDD.Size = new Size(71, 24);
            btnOpen_PDD.Text = "Открыть";
            btnOpen_PDD.ToolTipText = "Открыть CSV";
            btnOpen_PDD.Click += BtnOpen_Click;
            // 
            // btnSave_PDD
            // 
            btnSave_PDD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSave_PDD.Name = "btnSave_PDD";
            btnSave_PDD.Size = new Size(87, 24);
            btnSave_PDD.Text = "Сохранить";
            btnSave_PDD.ToolTipText = "Сохранить CSV";
            btnSave_PDD.Click += BtnSave_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 27);
            // 
            // btnAdd_PDD
            // 
            btnAdd_PDD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnAdd_PDD.Name = "btnAdd_PDD";
            btnAdd_PDD.Size = new Size(80, 24);
            btnAdd_PDD.Text = "Добавить";
            btnAdd_PDD.ToolTipText = "Добавить товар";
            btnAdd_PDD.Click += BtnAdd_Click;
            // 
            // btnEdit_PDD
            // 
            btnEdit_PDD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnEdit_PDD.Name = "btnEdit_PDD";
            btnEdit_PDD.Size = new Size(115, 24);
            btnEdit_PDD.Text = "Редактировать";
            btnEdit_PDD.ToolTipText = "Редактировать товар";
            btnEdit_PDD.Click += BtnEdit_Click;
            // 
            // btnDelete_PDD
            // 
            btnDelete_PDD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnDelete_PDD.Name = "btnDelete_PDD";
            btnDelete_PDD.Size = new Size(69, 24);
            btnDelete_PDD.Text = "Удалить";
            btnDelete_PDD.ToolTipText = "Удалить товар";
            btnDelete_PDD.Click += BtnDelete_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(6, 27);
            // 
            // btnSearch_PDD
            // 
            btnSearch_PDD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSearch_PDD.Name = "btnSearch_PDD";
            btnSearch_PDD.Size = new Size(56, 24);
            btnSearch_PDD.Text = "Поиск";
            btnSearch_PDD.ToolTipText = "Поиск товаров";
            btnSearch_PDD.Click += BtnSearch_Click;
            // 
            // btnSort_PDD
            // 
            btnSort_PDD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSort_PDD.Name = "btnSort_PDD";
            btnSort_PDD.Size = new Size(96, 24);
            btnSort_PDD.Text = "Сортировка";
            btnSort_PDD.ToolTipText = "Сортировка";
            btnSort_PDD.Click += BtnSort_Click;
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(6, 27);
            // 
            // btnStats_PDD
            // 
            btnStats_PDD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnStats_PDD.Name = "btnStats_PDD";
            btnStats_PDD.Size = new Size(88, 24);
            btnStats_PDD.Text = "Статистика";
            btnStats_PDD.ToolTipText = "Статистика";
            btnStats_PDD.Click += BtnStats_Click;
            // 
            // dataGridViewProducts_PDD
            // 
            dataGridViewProducts_PDD.AllowUserToAddRows = false;
            dataGridViewProducts_PDD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewProducts_PDD.BackgroundColor = SystemColors.AppWorkspace;
            dataGridViewProducts_PDD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewProducts_PDD.Columns.AddRange(new DataGridViewColumn[] { colCode, colName, colQuantity, colPrice, colDesc });
            dataGridViewProducts_PDD.Dock = DockStyle.Fill;
            dataGridViewProducts_PDD.Location = new Point(0, 57);
            dataGridViewProducts_PDD.Margin = new Padding(4, 5, 4, 5);
            dataGridViewProducts_PDD.Name = "dataGridViewProducts_PDD";
            dataGridViewProducts_PDD.ReadOnly = true;
            dataGridViewProducts_PDD.RowHeadersWidth = 51;
            dataGridViewProducts_PDD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewProducts_PDD.Size = new Size(1333, 799);
            dataGridViewProducts_PDD.TabIndex = 2;
            // 
            // colCode
            // 
            colCode.HeaderText = "Код";
            colCode.MinimumWidth = 6;
            colCode.Name = "colCode";
            colCode.ReadOnly = true;
            // 
            // colName
            // 
            colName.HeaderText = "Название";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.HeaderText = "Количество";
            colQuantity.MinimumWidth = 6;
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Цена";
            colPrice.MinimumWidth = 6;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colDesc
            // 
            colDesc.HeaderText = "Описание";
            colDesc.MinimumWidth = 6;
            colDesc.Name = "colDesc";
            colDesc.ReadOnly = true;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabelInfo, statusLabelStats });
            statusStrip.Location = new Point(0, 856);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 19, 0);
            statusStrip.Size = new Size(1333, 26);
            statusStrip.TabIndex = 3;
            statusStrip.Text = "statusStrip1";
            // 
            // statusLabelInfo
            // 
            statusLabelInfo.Name = "statusLabelInfo";
            statusLabelInfo.Size = new Size(57, 20);
            statusLabelInfo.Text = "Готово";
            // 
            // statusLabelStats
            // 
            statusLabelStats.Name = "statusLabelStats";
            statusLabelStats.Size = new Size(1256, 20);
            statusLabelStats.Spring = true;
            statusLabelStats.TextAlign = ContentAlignment.MiddleRight;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1333, 882);
            Controls.Add(dataGridViewProducts_PDD);
            Controls.Add(statusStrip);
            Controls.Add(toolStrip);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1061, 744);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Оптовая база - Управление товарами";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts_PDD).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }



        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem_PDD;
        private System.Windows.Forms.ToolStripMenuItem menuOpen_PDD;
        private System.Windows.Forms.ToolStripMenuItem menuSave_PDD;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuExit_PDD;
        private System.Windows.Forms.ToolStripMenuItem productsToolStripMenuItem_PDD;
        private System.Windows.Forms.ToolStripMenuItem menuAdd_PDD;
        private System.Windows.Forms.ToolStripMenuItem menuEdit_PDD;
        private System.Windows.Forms.ToolStripMenuItem menuDelete_PDD;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem menuSearch_PDD;
        private System.Windows.Forms.ToolStripMenuItem menuSort_PDD;
        private System.Windows.Forms.ToolStripMenuItem statsToolStripMenuItem_PDD;
        private System.Windows.Forms.ToolStripMenuItem menuStats_PDD;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem_PDD;
        private System.Windows.Forms.ToolStripMenuItem menuAbout_PDD;
        private System.Windows.Forms.ToolStripMenuItem menuGuide_PDD;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton btnOpen_PDD;
        private System.Windows.Forms.ToolStripButton btnSave_PDD;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton btnAdd_PDD;
        private System.Windows.Forms.ToolStripButton btnEdit_PDD;
        private System.Windows.Forms.ToolStripButton btnDelete_PDD;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton btnSearch_PDD;
        private System.Windows.Forms.ToolStripButton btnSort_PDD;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripButton btnStats_PDD;
        private System.Windows.Forms.DataGridView dataGridViewProducts_PDD;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDesc;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabelInfo;
        private System.Windows.Forms.ToolStripStatusLabel statusLabelStats;
    }
}