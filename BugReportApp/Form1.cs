using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BugReportApp
{
    public partial class Form1 : Form
    {
        private string screenshotPath = string.Empty;
        private string reportsFolder = Path.Combine(Application.StartupPath, "BugReports");

        public Form1()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Заполняем комбобокс с приоритетами
            cmbPriority.Items.AddRange(new string[] { "Низкий", "Средний", "Высокий", "Критический" });
            cmbPriority.SelectedIndex = 1;

            // Заполняем комбобокс с типами багов
            cmbBugType.Items.AddRange(new string[] { "Функциональный", "UI/UX", "Производительность", "Безопасность", "Другое" });
            cmbBugType.SelectedIndex = 0;

            // Устанавливаем текущую дату
            dtpDateFound.Value = DateTime.Now;

            // Создаем папку для отчетов если не существует
            if (!Directory.Exists(reportsFolder))
                Directory.CreateDirectory(reportsFolder);

            lblReportsFolder.Text = reportsFolder;
        }

        private void btnAttachScreenshot_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.bmp;*.jpg;*.jpeg;*.png)|*.bmp;*.jpg;*.jpeg;*.png";
                openFileDialog.Title = "Выберите скриншот";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    screenshotPath = openFileDialog.FileName;
                    lblScreenshotPath.Text = Path.GetFileName(screenshotPath);
                    MessageBox.Show("Скриншот успешно прикреплен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                try
                {
                    BugReport bugReport = new BugReport
                    {
                        Title = txtTitle.Text,
                        Description = txtDescription.Text,
                        StepsToReproduce = txtSteps.Text,
                        ExpectedResult = txtExpected.Text,
                        ActualResult = txtActual.Text,
                        Priority = cmbPriority.SelectedItem.ToString(),
                        BugType = cmbBugType.SelectedItem.ToString(),
                        DateFound = dtpDateFound.Value,
                        Reporter = txtReporter.Text,
                        ScreenshotPath = screenshotPath,
                        UserId = textBoxId.Text // Добавьте эту строку
                    };

                    SaveBugReport(bugReport);
                    ClearForm();

                    MessageBox.Show("Баг-репорт успешно сохранен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите заголовок баг-репорта!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Введите описание проблемы!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescription.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSteps.Text))
            {
                MessageBox.Show("Опишите шаги для воспроизведения!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSteps.Focus();
                return false;
            }

            return true;
        }

        private void SaveBugReport(BugReport bugReport)
        {
            if (!Directory.Exists(reportsFolder))
                Directory.CreateDirectory(reportsFolder);

            // Добавляем UserId в имя файла
            string userIdPart = string.IsNullOrEmpty(bugReport.UserId) ? "" : $"_{bugReport.UserId}";
            string fileName = $"BugReport{userIdPart}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            string filePath = Path.Combine(reportsFolder, fileName);
            bugReport.FilePath = filePath;

            string screenshotFileName = string.Empty;

            // Копируем скриншот в папку с отчетами
            if (!string.IsNullOrEmpty(bugReport.ScreenshotPath) && File.Exists(bugReport.ScreenshotPath))
            {
                string screenshotUserIdPart = string.IsNullOrEmpty(bugReport.UserId) ? "" : $"_{bugReport.UserId}";
                screenshotFileName = $"Screenshot{screenshotUserIdPart}_{DateTime.Now:yyyyMMdd_HHmmss}" + Path.GetExtension(bugReport.ScreenshotPath);
                string screenshotDestPath = Path.Combine(reportsFolder, screenshotFileName);
                File.Copy(bugReport.ScreenshotPath, screenshotDestPath);
            }

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine("=== БАГ-РЕПОРТ ===");
                writer.WriteLine($"Заголовок: {bugReport.Title}");
                writer.WriteLine($"Дата обнаружения: {bugReport.DateFound:dd.MM.yyyy HH:mm}");
                writer.WriteLine($"Приоритет: {bugReport.Priority}");
                writer.WriteLine($"Тип бага: {bugReport.BugType}");
                writer.WriteLine($"Отправитель: {bugReport.Reporter}");
                writer.WriteLine($"ID пользователя: {bugReport.UserId}"); // Добавьте эту строку
                writer.WriteLine();
                writer.WriteLine("Описание:");
                writer.WriteLine(bugReport.Description);
                writer.WriteLine();
                writer.WriteLine("Шаги воспроизведения:");
                writer.WriteLine(bugReport.StepsToReproduce);
                writer.WriteLine();
                writer.WriteLine("Ожидаемый результат:");
                writer.WriteLine(bugReport.ExpectedResult);
                writer.WriteLine();
                writer.WriteLine("Фактический результат:");
                writer.WriteLine(bugReport.ActualResult);
                writer.WriteLine();
                writer.WriteLine($"Скриншот: {(string.IsNullOrEmpty(screenshotFileName) ? "Не прикреплен" : screenshotFileName)}");
            }
        }

        private void ClearForm()
        {
            txtTitle.Clear();
            txtDescription.Clear();
            txtSteps.Clear();
            txtExpected.Clear();
            txtActual.Clear();
            txtReporter.Clear();
            textBoxId.Clear();
            cmbPriority.SelectedIndex = 1;
            cmbBugType.SelectedIndex = 0;
            dtpDateFound.Value = DateTime.Now;
            screenshotPath = string.Empty;
            lblScreenshotPath.Text = "Не прикреплен";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // Выбор папки для хранения отчетов
        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Выберите папку для сохранения отчетов";
                folderDialog.SelectedPath = reportsFolder;
                folderDialog.ShowNewFolderButton = true;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    reportsFolder = folderDialog.SelectedPath;
                    lblReportsFolder.Text = reportsFolder;
                    MessageBox.Show($"Папка для отчетов изменена на:\n{reportsFolder}", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Просмотр всех отчетов
        private void btnViewReports_Click(object sender, EventArgs e)
        {
            ReportsListForm reportsForm = new ReportsListForm(reportsFolder);
            reportsForm.Show();
        }
    }
}