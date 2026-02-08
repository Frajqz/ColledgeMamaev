using System.Windows;
using CollegeManagementApp.Models;

namespace CollegeManagementApp
{
    public partial class DisciplineEditDialog : Window
    {
        public Discipline Discipline { get; }

        public DisciplineEditDialog(Discipline existingDiscipline = null)
        {
            InitializeComponent();

            Discipline = existingDiscipline ?? CreateDefaultDiscipline();
            Title = existingDiscipline == null ? "Добавление дисциплины" : "Редактирование дисциплины";

            DataContext = this;
        }

        private Discipline CreateDefaultDiscipline()
        {
            return new Discipline
            {
                Hours = 108,
                SemesterCount = 1
            };
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateDisciplineData()) return;

            DialogResult = true;
            Close();
        }

        private bool ValidateDisciplineData()
        {
            if (string.IsNullOrWhiteSpace(Discipline.DisciplineCode) ||
                string.IsNullOrWhiteSpace(Discipline.DisciplineName))
            {
                ShowErrorMessage("Код и название дисциплины обязательны");
                return false;
            }

            if (Discipline.Hours <= 0)
            {
                ShowErrorMessage("Количество часов должно быть больше 0");
                return false;
            }

            return true;
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}