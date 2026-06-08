namespace AlinaBitkova.WinForms.Forms
{
    partial class EditRequestForm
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
            this.Text = "Редактирование заявки - Алина Биткова";
            this.Size = new Size(600, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = System.Drawing.Color.White;

            int currentY = 20;

            // Заголовок
            var lblTitle = new Label();
            lblTitle.Text = "✏️ Редактирование заявки";
            lblTitle.Location = new Point(20, currentY);
            lblTitle.Size = new Size(300, 30);
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(102, 126, 234);
            this.Controls.Add(lblTitle);
            currentY += 45;

            // Тема
            var lblTitleText = new Label();
            lblTitleText.Text = "Тема обращения:";
            lblTitleText.Location = new Point(20, currentY);
            lblTitleText.Size = new Size(150, 25);
            lblTitleText.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblTitleText);

            this.txtTitle = new TextBox();
            this.txtTitle.Location = new Point(20, currentY + 25);
            this.txtTitle.Size = new Size(540, 25);
            this.Controls.Add(this.txtTitle);
            currentY += 60;

            // Автор
            var lblAuthor = new Label();
            lblAuthor.Text = "Автор:";
            lblAuthor.Location = new Point(20, currentY);
            lblAuthor.Size = new Size(80, 25);
            lblAuthor.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblAuthor);

            this.txtAuthorName = new TextBox();
            this.txtAuthorName.Location = new Point(20, currentY + 25);
            this.txtAuthorName.Size = new Size(250, 25);
            this.Controls.Add(this.txtAuthorName);

            var lblEmail = new Label();
            lblEmail.Text = "Email:";
            lblEmail.Location = new Point(290, currentY);
            lblEmail.Size = new Size(80, 25);
            lblEmail.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblEmail);

            this.txtAuthorEmail = new TextBox();
            this.txtAuthorEmail.Location = new Point(290, currentY + 25);
            this.txtAuthorEmail.Size = new Size(270, 25);
            this.Controls.Add(this.txtAuthorEmail);
            currentY += 60;

            // Телефон
            var lblPhone = new Label();
            lblPhone.Text = "Телефон:";
            lblPhone.Location = new Point(20, currentY);
            lblPhone.Size = new Size(80, 25);
            lblPhone.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblPhone);

            this.txtPhone = new TextBox();
            this.txtPhone.Location = new Point(20, currentY + 25);
            this.txtPhone.Size = new Size(250, 25);
            this.Controls.Add(this.txtPhone);

            var lblPriority = new Label();
            lblPriority.Text = "Приоритет:";
            lblPriority.Location = new Point(290, currentY);
            lblPriority.Size = new Size(80, 25);
            lblPriority.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblPriority);

            this.cmbPriority = new ComboBox();
            this.cmbPriority.Location = new Point(290, currentY + 25);
            this.cmbPriority.Size = new Size(270, 25);
            this.cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPriority.Items.AddRange(new object[] { "🟢 Низкий", "🟡 Обычный", "🟠 Высокий", "🔴 Критический" });
            this.Controls.Add(this.cmbPriority);
            currentY += 60;

            // Статус
            var lblStatus = new Label();
            lblStatus.Text = "Статус:";
            lblStatus.Location = new Point(20, currentY);
            lblStatus.Size = new Size(80, 25);
            lblStatus.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblStatus);

            this.cmbStatus = new ComboBox();
            this.cmbStatus.Location = new Point(20, currentY + 25);
            this.cmbStatus.Size = new Size(250, 25);
            this.cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] { "🟡 Новая", "🔵 В работе", "🟢 Выполнена", "⚫ Отменена" });
            this.Controls.Add(this.cmbStatus);
            currentY += 60;

            // Описание
            var lblDescription = new Label();
            lblDescription.Text = "Описание проблемы:";
            lblDescription.Location = new Point(20, currentY);
            lblDescription.Size = new Size(150, 25);
            lblDescription.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblDescription);

            this.rtbDescription = new RichTextBox();
            this.rtbDescription.Location = new Point(20, currentY + 25);
            this.rtbDescription.Size = new Size(540, 80);
            this.Controls.Add(this.rtbDescription);
            currentY += 120;

            // Ответ техподдержки
            var lblResponse = new Label();
            lblResponse.Text = "Ответ техподдержки:";
            lblResponse.Location = new Point(20, currentY);
            lblResponse.Size = new Size(150, 25);
            lblResponse.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblResponse);

            this.rtbResponse = new RichTextBox();
            this.rtbResponse.Location = new Point(20, currentY + 25);
            this.rtbResponse.Size = new Size(540, 80);
            this.Controls.Add(this.rtbResponse);
            currentY += 120;

            // Кнопки
            this.btnSave = new Button();
            this.btnSave.Text = "💾 Сохранить";
            this.btnSave.Location = new Point(170, currentY);
            this.btnSave.Size = new Size(130, 40);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(67, 233, 123);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnSave.Cursor = Cursors.Hand;
            this.btnSave.Click += BtnSave_Click;
            this.Controls.Add(this.btnSave);

            this.btnCancel = new Button();
            this.btnCancel.Text = "❌ Отмена";
            this.btnCancel.Location = new Point(320, currentY);
            this.btnCancel.Size = new Size(130, 40);
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(200, 200, 200);
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new Font("Segoe UI", 10);
            this.btnCancel.Cursor = Cursors.Hand;
            this.btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(this.btnCancel);
        }
    }
}