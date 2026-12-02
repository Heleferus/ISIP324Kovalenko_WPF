using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ISIP324Kovalenko_WPF.Windows
{
    /// <summary>
    /// Логика взаимодействия для SaveAssmeblyWindow.xaml
    /// </summary>
    public partial class SaveAssmeblyWindow : Window
    {
        public SaveAssmeblyWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string assemblyName = AssemblyNameTextBox.Text.Trim();
            string author = AuthorTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(assemblyName) || string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var assemblyExists = Core.Context.assembly_.Any(a => a.name == assemblyName);
            if (assemblyExists)
            {
                MessageBox.Show("Сборка с таким названием уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var assembly = new assembly_ { name = assemblyName, author = author };
            Core.Context.assembly_.Add(assembly);
            Core.Context.SaveChanges();
            MessageBox.Show("Сборка успешно сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
