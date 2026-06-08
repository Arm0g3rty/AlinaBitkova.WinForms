namespace AlinaBitkova.WinForms.Forms
{
    partial class CreateRequestForm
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
            this.Text = "Создание новой заявки - Алина Биткова";
            this.Size = new Size(550, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = System.Drawing.Color.White;

            // Заголовок
            var lblTitle = new Label();
            lblTitle.Text = "📝 Новая заявка в техподдержку";
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(300, 30);
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(102, 126, 234);
            this.Controls.Add(lblTitle);

            // Тема
            var lblTitleText = new Label();
            lblTitleText.Text = "Тема обращения:*";
            lblTitleText.Location = new Point(20, 60);
            lblTitleText.Size = new Size(150, 25);
            lblTitleText.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblTitleText);

            this.txtTitle = new TextBox();
            this.txtTitle.Location = new Point(20, 90);
            this.txtTitle.Size = new Size(490, 25);
            this.txtTitle.Font = new Font("Segoe UI", 10);
            this.Controls.Add(this.txtTitle);

            // Автор
            var lblAuthor = new Label();
            lblAuthor.Text = "Ваше имя:*";
            lblAuthor.Location = new Point(20, 130);
            lblAuthor.Size = new Size(150, 25);
            lblAuthor.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblAuthor);

            this.txtAuthorName = new TextBox();
            this.txtAuthorName.Location = new Point(20, 160);
            this.txtAuthorName.Size = new Size(230, 25);
            this.txtAuthorName.Font = new Font("Segoe UI", 10);
            this.Controls.Add(this.txtAuthorName);

            // Email
            var lblEmail = new Label();
            lblEmail.Text = "Email:";
            lblEmail.Location = new Point(280, 130);
            lblEmail.Size = new Size(100, 25);
            lblEmail.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblEmail);

            this.txtAuthorEmail = new TextBox();
            this.txtAuthorEmail.Location = new Point(280, 160);
            this.txtAuthorEmail.Size = new Size(230, 25);
            this.txtAuthorEmail.Font = new Font("Segoe UI", 10);
            this.txtAuthorEmail.Text = "";
            this.Controls.Add(this.txtAuthorEmail);

            // Телефон
            var lblPhone = new Label();
            lblPhone.Text = "Телефон:";
            lblPhone.Location = new Point(20, 200);
            lblPhone.Size = new Size(150, 25);
            lblPhone.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblPhone);

            this.txtPhone = new TextBox();
            this.txtPhone.Location = new Point(20, 230);
            this.txtPhone.Size = new Size(230, 25);
            this.txtPhone.Font = new Font("Segoe UI", 10);
            this.Controls.Add(this.txtPhone);

            // Приоритет
            var lblPriority = new Label();
            lblPriority.Text = "Приоритет:";
            lblPriority.Location = new Point(280, 200);
            lblPriority.Size = new Size(100, 25);
            lblPriority.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblPriority);

            this.cmbPriority = new ComboBox();
            this.cmbPriority.Location = new Point(280, 230);
            this.cmbPriority.Size = new Size(230, 25);
            this.cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPriority.Font = new Font("Segoe UI", 10);
            this.cmbPriority.Items.AddRange(new object[] { "🟢 Низкий", "🟡 Обычный", "🟠 Высокий", "🔴 Критический" });
            this.cmbPriority.SelectedIndex = 1;
            this.Controls.Add(this.cmbPriority);

            // Описание
            var lblDescription = new Label();
            lblDescription.Text = "Описание проблемы:*";
            lblDescription.Location = new Point(20, 270);
            lblDescription.Size = new Size(150, 25);
            lblDescription.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblDescription);

            this.rtbDescription = new RichTextBox();
            this.rtbDescription.Location = new Point(20, 300);
            this.rtbDescription.Size = new Size(490, 100);
            this.rtbDescription.Font = new Font("Segoe UI", 10);
            this.rtbDescription.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(this.rtbDescription);

            // Кнопки
            this.btnCreate = new Button();
            this.btnCreate.Text = "✅ Создать заявку";
            this.btnCreate.Location = new Point(150, 420);
            this.btnCreate.Size = new Size(140, 40);
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(102, 126, 234);
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.FlatStyle = FlatStyle.Flat;
            this.btnCreate.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnCreate.Cursor = Cursors.Hand;
            this.btnCreate.Click += BtnCreate_Click;
            this.Controls.Add(this.btnCreate);

            this.btnCancel = new Button();
            this.btnCancel.Text = "❌ Отмена";
            this.btnCancel.Location = new Point(310, 420);
            this.btnCancel.Size = new Size(140, 40);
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