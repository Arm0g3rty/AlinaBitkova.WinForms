using AlinaBitkova.WinForms.Services;

namespace AlinaBitkova.WinForms.Forms
{
    /// <summary>
    /// Форма для создания новой заявки
    /// Разработчик: Алина Биткова
    /// </summary>
    public partial class CreateRequestForm : Form
    {
        private ApiClient _apiClient;
        private TextBox txtTitle, txtAuthorName, txtAuthorEmail, txtPhone;
        private ComboBox cmbPriority;
        private RichTextBox rtbDescription;
        private Button btnCreate, btnCancel;

        public CreateRequestForm(ApiClient apiClient)
        {
            _apiClient = apiClient;
            InitializeComponent();
        }

        private async void BtnCreate_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Введите тему обращения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAuthorName.Text))
                {
                    MessageBox.Show("Введите ваше имя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(rtbDescription.Text))
                {
                    MessageBox.Show("Опишите проблему!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string priority = cmbPriority.SelectedItem?.ToString() switch
                {
                    "🟢 Низкий" => "Low",
                    "🟡 Обычный" => "Normal",
                    "🟠 Высокий" => "High",
                    "🔴 Критический" => "Critical",
                    _ => "Normal"
                };

                var newRequest = new Request
                {
                    Title = txtTitle.Text,
                    AuthorName = txtAuthorName.Text,
                    AuthorEmail = txtAuthorEmail.Text,
                    PhoneNumber = txtPhone.Text,
                    Priority = priority,
                    Description = rtbDescription.Text
                };

                await _apiClient.CreateRequestAsync(newRequest);
                MessageBox.Show("Заявка успешно создана!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}