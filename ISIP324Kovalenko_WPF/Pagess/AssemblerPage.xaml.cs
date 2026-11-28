using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Data.Entity;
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
    /// Логика взаимодействия для AssemblerPage.xaml
    /// </summary>
    public partial class AssemblerPage : Page
    {
        public List<basepart_> AllParts { get; set; }
        public AssemblerPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            AllParts = Core.Context.basepart_.ToList();

            var manufacturers = new List<manufacturer_>
            {
                new manufacturer_ { id = 0, name = "Все производители" }
            };
            manufacturers.AddRange(Core.Context.manufacturer_.OrderBy(m => m.name).ToList());
            ManufacturerComboBox.ItemsSource = manufacturers;

            var types = new List<parttype_>
            {
                new parttype_ { id = 0, name = "Все типы" }
            };
            types.AddRange(Core.Context.parttype_.OrderBy(t => t.name).ToList());
            ComponentTypeComboBox.ItemsSource = types;

            ManufacturerComboBox.SelectedIndex = 0;
            ComponentTypeComboBox.SelectedIndex = 0;
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (AllParts == null) return;
            string searchText = SearchTextBox.Text == null ? string.Empty : SearchTextBox.Text.Trim().ToLower();

            var manufacturer = ManufacturerComboBox.SelectedItem as manufacturer_;
            var componentType = ComponentTypeComboBox.SelectedItem as parttype_;

            var filteredParts = new List<basepart_>();

            foreach (var part in AllParts)
            {
                bool matchesSearch = string.IsNullOrEmpty(searchText) || part.name.ToLower().Contains(searchText);
                bool matchesManufacturer = manufacturer == null || manufacturer.id == 0 || part.manufacturer_.id == manufacturer.id;
                bool matchesComponentType = componentType == null || componentType.id == 0 || part.parttype_.id == componentType.id;
                if (matchesSearch && matchesManufacturer && matchesComponentType)
                {
                    filteredParts.Add(part);
                }
            }
            PartsListBox.ItemsSource = filteredParts;
            ResultsTextBlock.Text = "Найдено комплектующих: " + filteredParts.Count;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = string.Empty;
            ManufacturerComboBox.SelectedIndex = 0;
            ComponentTypeComboBox.SelectedIndex = 0;
            ApplyFilters();
        }

        private void SaveBuildButton_Click(object sender, RoutedEventArgs e)
        {
        }   
    }
}
