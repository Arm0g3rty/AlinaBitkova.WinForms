using AlinaBitkova.WinForms.Services;

namespace AlinaBitkova.WinForms.Forms
{
    /// <summary>
    /// Форма для редактирования заявки
    /// Разработчик: Алина Биткова
    /// </summary>
    public partial class EditRequestForm : Form
    {
        private ApiClient _apiClient;
        private Guid _requestId;
        private Request _request;
        private TextBox txtTitle, txtAuthorName, txtAuthorEmail, txtPhone;
        private ComboBox cmbPriority, cmbStatus;
        private RichTextBox rtbDescription, rtbResponse;
        private Button btnSave, btnCancel;

        public EditRequestForm(ApiClient apiClient, Guid requestId)
        {
            _apiClient = apiClient;
            _requestId = requestId;
            InitializeComponent();
            LoadRequest();
        }

        private async void LoadRequest()
        {
            try
            {
                var requests = await _apiClient.GetAllRequestsAsync();
                _request = requests.FirstOrDefault(r => r.Id == _requestId);

                if (_request == null)
                {
                    MessageBox.Show("Заявка не найдена!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                txtTitle.Text = _request.Title;
                txtAuthorName.Text = _request.AuthorName;
                txtAuthorEmail.Text = _request.AuthorEmail;
                txtPhone.Text = _request.PhoneNumber;
                rtbDescription.Text = _request.Description;
                rtbResponse.Text = _request.SupportResponse;

                string priorityDisplay = _request.Priority switch
                {
                    "Low" => "🟢 Низкий",
                    "Normal" => "🟡 Обычный",
                    "High" => "🟠 Высокий",
                    "Critical" => "🔴 Критический",
                    _ => "🟡 Обычный"
                };
                cmbPriority.SelectedItem = priorityDisplay;

                string statusDisplay = _request.Status switch
                {
                    "New" => "🟡 Новая",
                    "InProgress" => "🔵 В работе",
                    "Resolved" => "🟢 Выполнена",
                    "Cancelled" => "⚫ Отменена",
                    _ => "🟡 Новая"
                };
                cmbStatus.SelectedItem = statusDisplay;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                string priority = cmbPriority.SelectedItem?.ToString() switch
                {
                    "🟢 Низкий" => "Low",
                    "🟡 Обычный" => "Normal",
                    "🟠 Высокий" => "High",
                    "🔴 Критический" => "Critical",
                    _ => "Normal"
                };

                string status = cmbStatus.SelectedItem?.ToString() switch
                {
                    "🟡 Новая" => "New",
                    "🔵 В работе" => "InProgress",
                    "🟢 Выполнена" => "Resolved",
                    "⚫ Отменена" => "Cancelled",
                    _ => "New"
                };

                _request.Title = txtTitle.Text;
                _request.AuthorName = txtAuthorName.Text;
                _request.AuthorEmail = txtAuthorEmail.Text;
                _request.PhoneNumber = txtPhone.Text;
                _request.Priority = priority;
                _request.Description = rtbDescription.Text;
                _request.SupportResponse = rtbResponse.Text;

                await _apiClient.UpdateRequestAsync(_requestId, _request);

                if (_request.Status != status)
                {
                    await _apiClient.ChangeStatusAsync(_requestId, status);
                }

                if (!string.IsNullOrEmpty(rtbResponse.Text) && status != "Resolved")
                {
                    await _apiClient.AddResponseAsync(_requestId, rtbResponse.Text);
                }

                MessageBox.Show("Заявка успешно обновлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}