using System.Data;
using AlinaBitkova.WinForms.Services;

namespace AlinaBitkova.WinForms.Forms
{
    /// <summary>
    /// Главная форма приложения - Система учета обращений в техподдержку
    /// Разработчик: Алина Биткова
    /// </summary>
    public partial class MainForm : Form
    {
        private ApiClient _apiClient;
        private DataGridView dgvRequests;
        private Panel statsPanel;
        private Label lblTotal, lblNew, lblInProgress, lblResolved, lblCancelled;
        private Button btnCreate, btnEdit, btnDelete, btnRefresh, btnChangeStatus;
        private ComboBox cmbFilter;
        private System.Windows.Forms.Timer refreshTimer;

        public MainForm()
        {
            InitializeComponent();
            _apiClient = new ApiClient("http://localhost:5164");
            LoadRequests();
            LoadStatistics();
            StartAutoRefresh();
        }

        private void StartAutoRefresh()
        {
            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 30000;
            refreshTimer.Tick += async (s, e) =>
            {
                await LoadRequests();
                await LoadStatistics();
            };
            refreshTimer.Start();
        }

        private void DgvRequests_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvRequests.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                var status = e.Value.ToString();
                e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                e.CellStyle.ForeColor = status switch
                {
                    "Новая" => Color.FromArgb(255, 107, 107),
                    "В работе" => Color.FromArgb(78, 205, 196),
                    "Выполнена" => Color.FromArgb(69, 183, 209),
                    "Отменена" => Color.FromArgb(150, 165, 184),
                    _ => Color.Black
                };
            }
        }

        private Label CreateStatLabel(string text, int x, int y, Color? color = null)
        {
            var label = new Label
            {
                Text = $"{text} 0",
                Location = new Point(x, y),
                Size = new Size(180, 40),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = color ?? Color.FromArgb(51, 51, 51),
                TextAlign = ContentAlignment.MiddleLeft
            };
            return label;
        }

        private Button CreateButton(string text, int x, int y, int width, int height, Color color)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private async void BtnCreate_Click(object? sender, EventArgs e)
        {
            var createForm = new CreateRequestForm(_apiClient);
            createForm.ShowDialog();
            await LoadRequests();
            await LoadStatistics();
        }

        private async void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedId = (Guid)dgvRequests.SelectedRows[0].Cells["Id"].Value;
            var editForm = new EditRequestForm(_apiClient, selectedId);
            editForm.ShowDialog();
            await LoadRequests();
            await LoadStatistics();
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить эту заявку?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                var selectedId = (Guid)dgvRequests.SelectedRows[0].Cells["Id"].Value;
                await _apiClient.DeleteRequestAsync(selectedId);
                await LoadRequests();
                await LoadStatistics();
                MessageBox.Show("Заявка успешно удалена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void BtnChangeStatus_Click(object? sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку для изменения статуса", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedId = (Guid)dgvRequests.SelectedRows[0].Cells["Id"].Value;
            var currentStatus = dgvRequests.SelectedRows[0].Cells["Status"].Value.ToString();

            var statusForm = new Form
            {
                Text = "Изменение статуса",
                Size = new Size(300, 150),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblStatus = new Label
            {
                Text = "Выберите новый статус:",
                Location = new Point(20, 20),
                Size = new Size(240, 25),
                Font = new Font("Segoe UI", 10)
            };

            var cmbStatus = new ComboBox
            {
                Location = new Point(20, 50),
                Size = new Size(240, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new[] { "New", "InProgress", "Resolved", "Cancelled" });

            string statusMap = currentStatus switch
            {
                "Новая" => "New",
                "В работе" => "InProgress",
                "Выполнена" => "Resolved",
                "Отменена" => "Cancelled",
                _ => "New"
            };
            cmbStatus.SelectedItem = statusMap;

            var btnOk = new Button
            {
                Text = "Применить",
                Location = new Point(100, 90),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(102, 126, 234),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            btnOk.FlatAppearance.BorderSize = 0;

            statusForm.Controls.AddRange(new Control[] { lblStatus, cmbStatus, btnOk });

            if (statusForm.ShowDialog() == DialogResult.OK)
            {
                await _apiClient.ChangeStatusAsync(selectedId, cmbStatus.SelectedItem?.ToString() ?? "New");
                await LoadRequests();
                await LoadStatistics();
                MessageBox.Show("Статус заявки успешно изменен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void BtnRefresh_Click(object? sender, EventArgs e)
        {
            await LoadRequests();
            await LoadStatistics();
        }

        private async void CmbFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            await LoadRequests();
        }

        private async Task LoadRequests()
        {
            try
            {
                var requests = await _apiClient.GetAllRequestsAsync();
                var filter = cmbFilter.SelectedItem?.ToString();

                var filteredRequests = filter switch
                {
                    "Новые" => requests.Where(r => r.Status == "New").ToList(),
                    "В работе" => requests.Where(r => r.Status == "InProgress").ToList(),
                    "Выполнены" => requests.Where(r => r.Status == "Resolved").ToList(),
                    "Отменены" => requests.Where(r => r.Status == "Cancelled").ToList(),
                    _ => requests
                };

                dgvRequests.Rows.Clear();
                foreach (var request in filteredRequests.OrderByDescending(r => r.CreatedAt))
                {
                    dgvRequests.Rows.Add(
                        request.Id,
                        request.Title,
                        request.AuthorName,
                        request.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                        request.GetStatusName(),
                        request.GetPriorityName(),
                        request.Description.Length > 100 ? request.Description.Substring(0, 100) + "..." : request.Description
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}\n\nУбедитесь, что API сервер запущен.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadStatistics()
        {
            try
            {
                var stats = await _apiClient.GetStatisticsAsync();
                lblTotal.Text = $"Всего: {stats.Total}";
                lblNew.Text = $"Новые: {stats.New}";
                lblInProgress.Text = $"В работе: {stats.InProgress}";
                lblResolved.Text = $"Выполнены: {stats.Resolved}";
                lblCancelled.Text = $"Отменены: {stats.Cancelled}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка статистики: {ex.Message}");
            }
        }
    }
}