using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

using System.IO.Compression;
using System.Runtime.InteropServices;

namespace BugReportApp
{
    public partial class ReportsListForm : Form
    {
        private string reportsFolder;

        // Обработчик для экспорта в Excel
        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            ExportToExcelAlternative();
        }

        // Обработчик для архивации
        private void BtnZip_Click(object sender, EventArgs e)
        {
            CreateZipArchive();
        }

        // Метод для извлечения описания из отчета
        private string ExtractDescriptionFromReport(string reportContent)
        {
            try
            {
                string[] lines = reportContent.Split('\n');
                bool inDescription = false;
                System.Text.StringBuilder description = new System.Text.StringBuilder();

                foreach (string line in lines)
                {
                    if (line.Trim() == "Описание:")
                    {
                        inDescription = true;
                        continue;
                    }
                    else if (line.Trim() == "Шаги воспроизведения:" && inDescription)
                    {
                        break;
                    }

                    if (inDescription && !string.IsNullOrWhiteSpace(line))
                    {
                        description.AppendLine(line.Trim());
                    }
                }

                return description.ToString().Trim();
            }
            catch
            {
                return "Не удалось извлечь описание";
            }
        }

        private void ExportToExcelAlternative()
        {
            try
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt";
                    saveDialog.FileName = $"BugReports_Export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        using (StreamWriter writer = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8))
                        {
                            // Заголовки
                            writer.WriteLine("Заголовок;Дата;Приоритет;Тип;Отправитель;User ID;Файл;Описание");

                            // Данные
                            foreach (ListViewItem item in listViewReports.Items)
                            {
                                string filePath = item.Tag.ToString();
                                string reportContent = File.ReadAllText(filePath);
                                string description = ExtractDescriptionFromReport(reportContent);

                                // Экранируем специальные символы
                                string title = EscapeCsv(item.SubItems[0].Text);
                                string date = EscapeCsv(item.SubItems[1].Text);
                                string priority = EscapeCsv(item.SubItems[2].Text);
                                string bugType = EscapeCsv(item.SubItems[3].Text);
                                string reporter = EscapeCsv(item.SubItems[4].Text);
                                string userId = EscapeCsv(item.SubItems[5].Text);
                                string fileName = EscapeCsv(item.SubItems[6].Text);
                                string desc = EscapeCsv(description);

                                writer.WriteLine($"{title};{date};{priority};{bugType};{reporter};{userId};{fileName};{desc}");
                            }
                        }

                        MessageBox.Show($"Данные успешно экспортированы в файл:\n{saveDialog.FileName}\n\nФайл можно открыть в Excel.",
                            "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Метод для экранирования CSV
        private string EscapeCsv(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";

            // Если текст содержит точку с запятой, кавычки или переносы строк - заключаем в кавычки
            if (text.Contains(";") || text.Contains("\"") || text.Contains("\n") || text.Contains("\r"))
            {
                text = text.Replace("\"", "\"\""); // Экранируем кавычки
                return $"\"{text}\"";
            }
            return text;
        }

        // Метод создания ZIP архива
        private void CreateZipArchive()
        {
            try
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "ZIP Archives (*.zip)|*.zip";
                    saveDialog.FileName = $"BugReports_Archive_{DateTime.Now:yyyyMMdd_HHmmss}.zip";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Создаем временную папку для копирования файлов
                        string tempFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
                        Directory.CreateDirectory(tempFolder);

                        try
                        {
                            // Копируем все отчеты и скриншоты во временную папку
                            string[] reportFiles = Directory.GetFiles(reportsFolder, "BugReport_*.txt", SearchOption.AllDirectories);
                            int copiedFiles = 0;

                            foreach (string reportFile in reportFiles)
                            {
                                // Копируем отчет
                                string destReportFile = Path.Combine(tempFolder, Path.GetFileName(reportFile));
                                File.Copy(reportFile, destReportFile);
                                copiedFiles++;

                                // Ищем и копируем связанный скриншот
                                string screenshotPath = GetScreenshotPathFromReport(reportFile);
                                if (!string.IsNullOrEmpty(screenshotPath) && File.Exists(screenshotPath))
                                {
                                    string destScreenshotFile = Path.Combine(tempFolder, Path.GetFileName(screenshotPath));
                                    File.Copy(screenshotPath, destScreenshotFile);
                                    copiedFiles++;
                                }
                            }

                            // Создаем ZIP архив
                            ZipFile.CreateFromDirectory(tempFolder, saveDialog.FileName, CompressionLevel.Optimal, false);

                            MessageBox.Show($"Архив успешно создан!\nФайлов в архиве: {copiedFiles}\nПуть: {saveDialog.FileName}",
                                "Архивация завершена", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        finally
                        {
                            // Удаляем временную папку
                            if (Directory.Exists(tempFolder))
                            {
                                Directory.Delete(tempFolder, true);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании архива: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public ReportsListForm(string folderPath)
        {
            reportsFolder = folderPath;
            InitializeComponent();

            // Устанавливаем текст метки после инициализации компонентов
            lblFolderInfo.Text = $"Path report: {reportsFolder}";

            // Добавляем колонки к ListView
            listViewReports.Columns.Add("Заголовок", 200);
            listViewReports.Columns.Add("Дата", 120);
            listViewReports.Columns.Add("Приоритет", 80);
            listViewReports.Columns.Add("Тип", 100);
            listViewReports.Columns.Add("Отправитель", 100);
            listViewReports.Columns.Add("User ID", 80);
            listViewReports.Columns.Add("Файл", 150);

            LoadReports();

            // Добавляем обработчик двойного клика
            listViewReports.DoubleClick += ListViewReports_DoubleClick;
        }

        private void ListViewReports_DoubleClick(object sender, EventArgs e)
        {
            if (listViewReports.SelectedItems.Count > 0)
            {
                string filePath = listViewReports.SelectedItems[0].Tag.ToString();
                OpenReportWithScreenshot(filePath);
            }
        }

        private void OpenReportWithScreenshot(string filePath)
        {
            try
            {
                // Читаем информацию о скриншоте из файла отчета
                string screenshotPath = GetScreenshotPathFromReport(filePath);

                if (!string.IsNullOrEmpty(screenshotPath) && File.Exists(screenshotPath))
                {
                    // Открываем форму со скриншотом
                    OpenScreenshotViewer(screenshotPath, Path.GetFileName(filePath));
                }
                else
                {
                    // Если скриншота нет, открываем обычный просмотрщик отчета
                    OpenReportViewer(filePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия отчета: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetScreenshotPathFromReport(string reportFilePath)
        {
            try
            {
                string[] lines = File.ReadAllLines(reportFilePath);

                foreach (string line in lines)
                {
                    if (line.StartsWith("Скриншот:") && !line.Contains("Не прикреплен"))
                    {
                        string screenshotInfo = line.Substring(10).Trim();

                        // Пробуем найти файл скриншота в папке с отчетами
                        string fileName = Path.GetFileName(screenshotInfo);
                        if (!string.IsNullOrEmpty(fileName))
                        {
                            string screenshotPath = Path.Combine(reportsFolder, fileName);
                            if (File.Exists(screenshotPath))
                                return screenshotPath;
                        }

                        // Если не нашли по имени файла, проверяем полный путь
                        if (File.Exists(screenshotInfo))
                            return screenshotInfo;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка чтения информации о скриншоте: {ex.Message}");
            }

            return null;
        }

        private void OpenScreenshotViewer(string screenshotPath, string reportFileName)
        {
            try
            {
                Form screenshotForm = new Form
                {
                    Text = $"Скриншот отчета: {reportFileName}",
                    Size = new Size(900, 700),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    BackColor = Color.White
                };

                PictureBox pictureBox = new PictureBox
                {
                    Location = new Point(10, 10),
                    Size = new Size(860, 600),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BorderStyle = BorderStyle.FixedSingle
                };

                // Загружаем изображение
                Image screenshot = Image.FromFile(screenshotPath);
                pictureBox.Image = screenshot;

                // Кнопка закрытия
                Button btnClose = new Button
                {
                    Text = "Закрыть",
                    Location = new Point(790, 620),
                    Size = new Size(80, 25)
                };
                btnClose.Click += (s, e) => screenshotForm.Close();

                // Кнопка просмотра текста отчета
                Button btnViewReport = new Button
                {
                    Text = "Просмотреть отчет",
                    Location = new Point(650, 620),
                    Size = new Size(120, 25)
                };
                btnViewReport.Click += (s, e) =>
                {
                    string reportPath = Path.Combine(reportsFolder, reportFileName);
                    OpenReportViewer(reportPath);
                };

                // Обработчик закрытия формы для освобождения ресурсов
                screenshotForm.FormClosed += (s, e) => screenshot.Dispose();

                screenshotForm.Controls.Add(pictureBox);
                screenshotForm.Controls.Add(btnClose);
                screenshotForm.Controls.Add(btnViewReport);
                screenshotForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки скриншота: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenReportViewer(string filePath)
        {
            try
            {
                string reportContent = File.ReadAllText(filePath);

                Form viewerForm = new Form
                {
                    Text = $"Просмотр отчета: {Path.GetFileName(filePath)}",
                    Size = new Size(700, 600),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    BackColor = Color.White
                };

                // Создаем панель для лучшего управления layout
                Panel mainPanel = new Panel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(10)
                };

                // Текстовое поле для содержимого отчета
                TextBox textBox = new TextBox
                {
                    Location = new Point(10, 10),
                    Size = new Size(mainPanel.Width - 20, mainPanel.Height - 60),
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                    Multiline = true,
                    ScrollBars = ScrollBars.Both,
                    ReadOnly = false,
                    Text = reportContent,
                    Font = new Font("Consolas", 9.5f),
                    BackColor = Color.WhiteSmoke,
                    BorderStyle = BorderStyle.Fixed3D,
                    Enabled = true,
                };

                // Панель для кнопок
                Panel buttonPanel = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 33,
                    BackColor = SystemColors.Control,
                    Padding = new Padding(10, 5, 10, 5)
                };

                // Кнопка поиска скриншота
                Button btnFindScreenshot = new Button
                {
                    Text = "Найти скриншот",
                    Size = new Size(110, 23),
                    Location = new Point(10, 5)
                };
                btnFindScreenshot.Click += (s, e) =>
                {
                    string screenshotPath = GetScreenshotPathFromReport(filePath);
                    if (!string.IsNullOrEmpty(screenshotPath) && File.Exists(screenshotPath))
                    {
                        OpenScreenshotViewer(screenshotPath, Path.GetFileName(filePath));
                    }
                    else
                    {
                        MessageBox.Show("Скриншот не найден для этого отчета.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                };

                // Кнопка копирования в буфер
                Button btnCopy = new Button
                {
                    Text = "Копировать",
                    Size = new Size(80, 23),
                    Location = new Point(130, 5)
                };
                btnCopy.Click += (s, e) =>
                {
                    try
                    {
                        Clipboard.SetText(reportContent);
                        MessageBox.Show("Содержимое отчета скопировано в буфер обмена!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка копирования: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                // Кнопка закрытия
                Button btnClose = new Button
                {
                    Text = "Закрыть",
                    Size = new Size(80, 23),
                    Location = new Point(220, 5),
                    DialogResult = DialogResult.OK
                };
                btnClose.Click += (s, e) => viewerForm.Close();

                // Добавляем элементы на форму
                buttonPanel.Controls.Add(btnFindScreenshot);
                buttonPanel.Controls.Add(btnCopy);
                buttonPanel.Controls.Add(btnClose);

                mainPanel.Controls.Add(textBox);
                mainPanel.Controls.Add(buttonPanel);

                viewerForm.Controls.Add(mainPanel);

                // Обработчик изменения размера для динамического изменения размера текстового поля
                viewerForm.Resize += (s, e) =>
                {
                    textBox.Width = mainPanel.Width - 40;
                    textBox.Height = mainPanel.Height - 80;
                };

                viewerForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия отчета: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadReports()
        {
            listViewReports.Items.Clear();

            if (!Directory.Exists(reportsFolder))
            {
                MessageBox.Show("Папка с отчетами не существует!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Используем SearchOption.AllDirectories для поиска во всех подпапках
                string[] reportFiles = Directory.GetFiles(reportsFolder, "BugReport_*.txt", SearchOption.AllDirectories);

                if (reportFiles.Length == 0)
                {
                    MessageBox.Show("В указанной папке не найдено отчетов!", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Array.Sort(reportFiles);
                Array.Reverse(reportFiles); // Новые отчеты сверху

                foreach (string filePath in reportFiles)
                {
                    try
                    {
                        var reportInfo = ReadReportInfo(filePath);
                        if (reportInfo != null)
                        {
                            ListViewItem item = new ListViewItem(reportInfo.Title);
                            item.SubItems.Add(reportInfo.DateFound);
                            item.SubItems.Add(reportInfo.Priority);
                            item.SubItems.Add(reportInfo.BugType);
                            item.SubItems.Add(reportInfo.Reporter);
                            item.SubItems.Add(reportInfo.UserId);
                            item.SubItems.Add(Path.GetFileName(filePath));
                            item.Tag = filePath; // Сохраняем путь к файлу в Tag

                            listViewReports.Items.Add(item);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Пропускаем поврежденные файлы
                        Console.WriteLine($"Ошибка чтения файла {filePath}: {ex.Message}");
                    }
                }

                // Обновляем заголовок формы с количеством отчетов
                this.Text = $"Список баг-репортов ({listViewReports.Items.Count})";
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Нет доступа к сетевой папке! Проверьте права доступа.", "Ошибка доступа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ioEx)
            {
                MessageBox.Show($"Ошибка доступа к сетевой папке: {ioEx.Message}", "Ошибка сети",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчетов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private ReportInfo ReadReportInfo(string filePath)
        {
            var reportInfo = new ReportInfo();

            try
            {
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    if (line.StartsWith("Заголовок:"))
                        reportInfo.Title = line.Substring(11).Trim();
                    else if (line.StartsWith("Дата обнаружения:"))
                        reportInfo.DateFound = line.Substring(18).Trim();
                    else if (line.StartsWith("Приоритет:"))
                        reportInfo.Priority = line.Substring(11).Trim();
                    else if (line.StartsWith("Тип бага:"))
                        reportInfo.BugType = line.Substring(9).Trim();
                    else if (line.StartsWith("Отправитель:"))
                        reportInfo.Reporter = line.Substring(13).Trim();
                    else if (line.StartsWith("ID пользователя:")) // Добавьте этот блок
                        reportInfo.UserId = line.Substring(16).Trim();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка чтения файла {filePath}: {ex.Message}");
                return null;
            }

            return string.IsNullOrEmpty(reportInfo.Title) ? null : reportInfo;
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void BtnOpenReport_Click(object sender, EventArgs e)
        {
            if (listViewReports.SelectedItems.Count > 0)
            {
                string filePath = listViewReports.SelectedItems[0].Tag.ToString();
                OpenReportWithScreenshot(filePath);
            }
            else
            {
                MessageBox.Show("Выберите отчет для просмотра!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDeleteReport_Click(object sender, EventArgs e)
        {
            if (listViewReports.SelectedItems.Count > 0)
            {
                string filePath = listViewReports.SelectedItems[0].Tag.ToString();
                string fileName = Path.GetFileName(filePath);

                DialogResult result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить отчет:\n{fileName}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        File.Delete(filePath);

                        // Удаляем связанный скриншот если существует
                        string screenshotPattern = Path.GetFileNameWithoutExtension(filePath).Replace("BugReport_", "Screenshot_");
                        string screenshotFolder = Path.GetDirectoryName(filePath);
                        if (Directory.Exists(screenshotFolder))
                        {
                            string[] screenshotFiles = Directory.GetFiles(screenshotFolder, screenshotPattern + ".*");
                            foreach (string screenshotFile in screenshotFiles)
                            {
                                File.Delete(screenshotFile);
                            }
                        }

                        LoadReports(); // Обновляем список
                        MessageBox.Show("Отчет удален!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите отчет для удаления!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    // Вспомогательный класс для хранения информации об отчете
    public class ReportInfo
    {
        public string Title { get; set; } = "Без названия";
        public string DateFound { get; set; } = "Не указана";
        public string Priority { get; set; } = "Не указан";
        public string BugType { get; set; } = "Не указан";
        public string Reporter { get; set; } = "Не указан";
        public string UserId { get; set; } = "Не указан";
    }
}