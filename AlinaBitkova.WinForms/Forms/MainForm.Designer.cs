namespace AlinaBitkova.WinForms.Forms
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Text = "Система учета обращений в техподдержку - Алина Биткова";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);

            // Панель статистики
            this.statsPanel = new Panel();
            this.statsPanel.Location = new Point(10, 10);
            this.statsPanel.Size = new Size(1160, 100);
            this.statsPanel.BackColor = System.Drawing.Color.White;
            this.statsPanel.BorderStyle = BorderStyle.FixedSingle;

            var lblStatsTitle = new Label();
            lblStatsTitle.Text = "📊 Статистика обращений";
            lblStatsTitle.Location = new Point(10, 5);
            lblStatsTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblStatsTitle.Size = new Size(200, 25);
            this.statsPanel.Controls.Add(lblStatsTitle);

            this.lblTotal = new Label();
            this.lblTotal.Location = new Point(10, 40);
            this.lblTotal.Size = new Size(180, 40);
            this.lblTotal.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.lblTotal.Text = "Всего: 0";
            this.statsPanel.Controls.Add(this.lblTotal);

            this.lblNew = new Label();
            this.lblNew.Location = new Point(220, 40);
            this.lblNew.Size = new Size(180, 40);
            this.lblNew.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.lblNew.ForeColor = System.Drawing.Color.FromArgb(255, 107, 107);
            this.lblNew.Text = "Новые: 0";
            this.statsPanel.Controls.Add(this.lblNew);

            this.lblInProgress = new Label();
            this.lblInProgress.Location = new Point(430, 40);
            this.lblInProgress.Size = new Size(180, 40);
            this.lblInProgress.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.lblInProgress.ForeColor = System.Drawing.Color.FromArgb(78, 205, 196);
            this.lblInProgress.Text = "В работе: 0";
            this.statsPanel.Controls.Add(this.lblInProgress);

            this.lblResolved = new Label();
            this.lblResolved.Location = new Point(640, 40);
            this.lblResolved.Size = new Size(180, 40);
            this.lblResolved.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.lblResolved.ForeColor = System.Drawing.Color.FromArgb(69, 183, 209);
            this.lblResolved.Text = "Выполнены: 0";
            this.statsPanel.Controls.Add(this.lblResolved);

            this.lblCancelled = new Label();
            this.lblCancelled.Location = new Point(850, 40);
            this.lblCancelled.Size = new Size(180, 40);
            this.lblCancelled.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.lblCancelled.ForeColor = System.Drawing.Color.FromArgb(150, 165, 184);
            this.lblCancelled.Text = "Отменены: 0";
            this.statsPanel.Controls.Add(this.lblCancelled);

            // Панель инструментов
            var toolPanel = new Panel();
            toolPanel.Location = new Point(10, 120);
            toolPanel.Size = new Size(1160, 50);

            this.btnCreate = new Button();
            this.btnCreate.Text = "➕ Создать заявку";
            this.btnCreate.Location = new Point(10, 10);
            this.btnCreate.Size = new Size(140, 35);
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(102, 126, 234);
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.FlatStyle = FlatStyle.Flat;
            this.btnCreate.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnCreate.Click += BtnCreate_Click;
            toolPanel.Controls.Add(this.btnCreate);

            this.btnEdit = new Button();
            this.btnEdit.Text = "✏️ Редактировать";
            this.btnEdit.Location = new Point(160, 10);
            this.btnEdit.Size = new Size(140, 35);
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(240, 147, 251);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.FlatStyle = FlatStyle.Flat;
            this.btnEdit.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnEdit.Click += BtnEdit_Click;
            toolPanel.Controls.Add(this.btnEdit);

            this.btnDelete = new Button();
            this.btnDelete.Text = "🗑️ Удалить";
            this.btnDelete.Location = new Point(310, 10);
            this.btnDelete.Size = new Size(140, 35);
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(245, 87, 108);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnDelete.Click += BtnDelete_Click;
            toolPanel.Controls.Add(this.btnDelete);

            this.btnChangeStatus = new Button();
            this.btnChangeStatus.Text = "🔄 Изменить статус";
            this.btnChangeStatus.Location = new Point(460, 10);
            this.btnChangeStatus.Size = new Size(160, 35);
            this.btnChangeStatus.BackColor = System.Drawing.Color.FromArgb(79, 172, 254);
            this.btnChangeStatus.ForeColor = System.Drawing.Color.White;
            this.btnChangeStatus.FlatStyle = FlatStyle.Flat;
            this.btnChangeStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnChangeStatus.Click += BtnChangeStatus_Click;
            toolPanel.Controls.Add(this.btnChangeStatus);

            this.btnRefresh = new Button();
            this.btnRefresh.Text = "🔄 Обновить";
            this.btnRefresh.Location = new Point(630, 10);
            this.btnRefresh.Size = new Size(120, 35);
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(67, 233, 123);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnRefresh.Click += BtnRefresh_Click;
            toolPanel.Controls.Add(this.btnRefresh);

            var lblFilter = new Label();
            lblFilter.Text = "Фильтр по статусу:";
            lblFilter.Location = new Point(770, 15);
            lblFilter.Size = new Size(120, 25);
            lblFilter.Font = new Font("Segoe UI", 10);
            toolPanel.Controls.Add(lblFilter);

            this.cmbFilter = new ComboBox();
            this.cmbFilter.Location = new Point(890, 12);
            this.cmbFilter.Size = new Size(150, 25);
            this.cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFilter.Items.AddRange(new object[] { "Все", "Новые", "В работе", "Выполнены", "Отменены" });
            this.cmbFilter.SelectedIndex = 0;
            this.cmbFilter.SelectedIndexChanged += CmbFilter_SelectedIndexChanged;
            toolPanel.Controls.Add(this.cmbFilter);

            // DataGridView
            this.dgvRequests = new DataGridView();
            this.dgvRequests.Location = new Point(10, 180);
            this.dgvRequests.Size = new Size(1160, 470);
            this.dgvRequests.BackgroundColor = System.Drawing.Color.White;
            this.dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequests.MultiSelect = false;
            this.dgvRequests.ReadOnly = true;
            this.dgvRequests.AllowUserToAddRows = false;
            this.dgvRequests.RowHeadersVisible = false;

            this.dgvRequests.Columns.Add("Id", "ID");
            this.dgvRequests.Columns["Id"]!.Visible = false;
            this.dgvRequests.Columns.Add("Title", "Тема");
            this.dgvRequests.Columns.Add("Author", "Автор");
            this.dgvRequests.Columns.Add("CreatedAt", "Дата создания");
            this.dgvRequests.Columns.Add("Status", "Статус");
            this.dgvRequests.Columns.Add("Priority", "Приоритет");
            this.dgvRequests.Columns.Add("Description", "Описание");
            this.dgvRequests.CellFormatting += DgvRequests_CellFormatting;

            this.Controls.Add(this.statsPanel);
            this.Controls.Add(toolPanel);
            this.Controls.Add(this.dgvRequests);
        }
    }
}