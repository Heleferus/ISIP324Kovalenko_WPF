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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ISIP324Kovalenko_WPF.Pagess
{
    /// <summary>
    /// Логика взаимодействия для SavedConfigsPage.xaml
    /// </summary>
    public partial class SavedConfigsPage : Page
    {
        public SavedConfigsPage()
        {
            InitializeComponent();
            AssembliesListBox.ItemsSource = Core.Context.assembly_.ToList();
            AssemblyPartsListBox.ItemsSource = null;
            SelectedAssemblyTitle.Text = "Выберите сборку слева";
        }

        private void AssembliesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedAssembly = AssembliesListBox.SelectedItem as assembly_;
            if (selectedAssembly == null)
            {
                AssemblyPartsListBox.ItemsSource = null;
                SelectedAssemblyTitle.Text = "Выберите сборку слева";
                return;
            }

            SelectedAssemblyTitle.Text = $"{selectedAssembly.name} — {selectedAssembly.TotalPrice:N0} ₽";
            AssemblyPartsListBox.ItemsSource = selectedAssembly.partassembly_.Where(pa => pa.basepart_ != null).Select(pa => pa.basepart_).ToList();
        }

    }
}
