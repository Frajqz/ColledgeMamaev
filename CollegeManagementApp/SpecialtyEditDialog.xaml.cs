using System.Windows;
using CollegeManagementApp.Models;

namespace CollegeManagementApp
{
    public partial class SpecialtyEditDialog : Window
    {
        public Specialty Specialty { get; }

        public SpecialtyEditDialog(Specialty existingSpecialty = null)
        {
            InitializeComponent();

            Specialty = existingSpecialty ?? CreateDefaultSpecialty();
            Title = DetermineWindowTitle(existingSpecialty);

            DataContext = this;
        }

        private Specialty CreateDefaultSpecialty()
        {
            return new Specialty
            {
                StudyDurationYears = 3
            };
        }

        private string DetermineWindowTitle(Specialty specialty)
        {
            return specialty == null ? "Добавление специальности" : "Редактирование специальности";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateSpecialtyData()) return;

            DialogResult = true;
            Close();
        }

        private bool ValidateSpecialtyData()
        {
            if (string.IsNullOrWhiteSpace(Specialty.SpecialtyCode) ||
                string.IsNullOrWhiteSpace(Specialty.SpecialtyName) ||
                string.IsNullOrWhiteSpace(Specialty.Qualification))
            {
                ShowValidationError("Все поля обязательны для заполнения");
                return false;
            }

            if (Specialty.StudyDurationYears <= 0)
            {
                ShowValidationError("Срок обучения должен быть больше 0");
                return false;
            }

            return true;
        }

        private void ShowValidationError(string message)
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