using System.Windows;
using CollegeManagementApp.Models;

namespace CollegeManagementApp
{
    public partial class ClassroomEditDialog : Window
    {
        public Classroom Classroom { get; }

        public ClassroomEditDialog(Classroom existingClassroom = null)
        {
            InitializeComponent();

            Classroom = existingClassroom ?? CreateDefaultClassroom();
            Title = DetermineWindowTitle(existingClassroom);

            DataContext = this;
        }

        private Classroom CreateDefaultClassroom()
        {
            return new Classroom
            {
                RoomType = "Лекционная",
                Capacity = 30
            };
        }

        private string DetermineWindowTitle(Classroom classroom)
        {
            return classroom == null ? "Добавление аудитории" : "Редактирование аудитории";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            DialogResult = true;
            Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(Classroom.RoomNumber))
            {
                ShowValidationError("Номер аудитории обязателен");
                return false;
            }

            if (Classroom.Capacity <= 0)
            {
                ShowValidationError("Вместимость должна быть больше 0");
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