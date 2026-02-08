using System;
using System.Windows;
using CollegeManagementApp.ViewModels;

namespace CollegeManagementApp
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();

            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            InitializeDayFilterComboBox();
            SetupWindowClosingHandler();
        }

        private void InitializeDayFilterComboBox()
        {
            var daysOfWeek = new string[]
            {
                "Понедельник",
                "Вторник",
                "Среда",
                "Четверг",
                "Пятница",
                "Суббота"
            };

            DayFilterComboBox.ItemsSource = daysOfWeek;
            DayFilterComboBox.SelectedIndex = 0;
        }

        private void SetupWindowClosingHandler()
        {
            Closing += (sender, e) => _viewModel.Dispose();
        }

        private void ExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            ExportDataToExcel();
        }

        private void ExportDataToExcel()
        {
            try
            {
                var saveFileDialog = CreateSaveFileDialog();

                if (saveFileDialog.ShowDialog() == true)
                {
                    ShowExportConfirmation(saveFileDialog.FileName);
                }
            }
            catch (Exception ex)
            {
                HandleExportError(ex);
            }
        }

        private Microsoft.Win32.SaveFileDialog CreateSaveFileDialog()
        {
            return new Microsoft.Win32.SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                FileName = $"Отчет_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
        }

        private void ShowExportConfirmation(string fileName)
        {
            MessageBox.Show($"Функция экспорта в Excel будет реализована позже.\nФайл: {fileName}",
                "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void HandleExportError(Exception ex)
        {
            MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}