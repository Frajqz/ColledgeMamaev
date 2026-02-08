using CollegeManagementApp.Data;
using System.Windows;
using System.Windows.Controls;

namespace CollegeManagementApp
{
    public partial class LibraryEditDialog : Window
    {
        public LibraryItem Item { get; }

        public LibraryEditDialog(LibraryItem existingItem = null)
        {
            InitializeComponent();

            Item = existingItem ?? CreateDefaultLibraryItem();
            Title = DetermineTitle(existingItem);

            InitializeUIFromItem();
        }

        private LibraryItem CreateDefaultLibraryItem()
        {
            return new LibraryItem
            {
                ItemType = "Книга",
                TotalCopies = 1,
                AvailableCopies = 1
            };
        }

        private string DetermineTitle(LibraryItem item)
        {
            return item == null ? "Добавление материала" : "Редактирование материала";
        }

        private void InitializeUIFromItem()
        {
            if (Item.ItemID == 0) return; // Новая запись

            TitleTextBox.Text = Item.Title;
            AuthorTextBox.Text = Item.Author;
            ISBNTextBox.Text = Item.ISBN;
            TotalCopiesTextBox.Text = Item.TotalCopies.ToString();
            AvailableCopiesTextBox.Text = Item.AvailableCopies.ToString();

            SelectComboBoxItem(TypeComboBox, Item.ItemType);
        }

        private void SelectComboBoxItem(ComboBox comboBox, string targetValue)
        {
            for (int i = 0; i < comboBox.Items.Count; i++)
            {
                var item = comboBox.Items[i] as ComboBoxItem;
                if (item?.Content.ToString() == targetValue)
                {
                    comboBox.SelectedIndex = i;
                    break;
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAndUpdateItem()) return;

            DialogResult = true;
            Close();
        }

        private bool ValidateAndUpdateItem()
        {
            UpdateItemFromUI();

            if (!ValidateRequiredFields()) return false;
            if (!ValidateCopies()) return false;

            UpdateItemTypeFromComboBox();

            return true;
        }

        private void UpdateItemFromUI()
        {
            Item.Title = TitleTextBox.Text?.Trim();
            Item.Author = AuthorTextBox.Text?.Trim();
            Item.ISBN = ISBNTextBox.Text?.Trim();
        }

        private bool ValidateRequiredFields()
        {
            if (string.IsNullOrWhiteSpace(Item.Title))
            {
                ShowValidationError("Название обязательно");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Item.Author))
            {
                ShowValidationError("Автор обязателен");
                return false;
            }

            return true;
        }

        private bool ValidateCopies()
        {
            if (!ParseIntField(TotalCopiesTextBox.Text, out int totalCopies, "Неверное количество экземпляров"))
                return false;
            Item.TotalCopies = totalCopies;

            if (!ParseIntField(AvailableCopiesTextBox.Text, out int availableCopies, "Неверное количество доступных экземпляров"))
                return false;
            Item.AvailableCopies = availableCopies;

            if (Item.AvailableCopies > Item.TotalCopies)
            {
                ShowValidationError("Доступных экземпляров не может быть больше общего количества");
                return false;
            }

            return true;
        }

        private bool ParseIntField(string text, out int result, string errorMessage)
        {
            if (int.TryParse(text, out result)) return true;

            ShowValidationError(errorMessage);
            return false;
        }

        private void UpdateItemTypeFromComboBox()
        {
            if (TypeComboBox.SelectedItem is ComboBoxItem selectedType)
            {
                Item.ItemType = selectedType.Content.ToString();
            }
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