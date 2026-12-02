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
        private readonly ObservableCollection<basepart_> _assemblyParts = new ObservableCollection<basepart_>();

        public AssemblerPage()
        {
            InitializeComponent();
            SavedPartsListBox.ItemsSource = _assemblyParts;
            UpdateTotalPrice();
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
            if (_assemblyParts.Count == 0)
            {
                MessageBox.Show("Сборка пуста. Добавьте комплектующие перед сохранением.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var saveWindow = new Windows.SaveAssmeblyWindow(_assemblyParts.ToList());
            saveWindow.ShowDialog();
        }

        private void AddInAssembly_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            var part = button.DataContext as basepart_;
            if (part == null) return;

            foreach (var assemblyPart in _assemblyParts)
            {
                if (assemblyPart.id == part.id)
                {
                    MessageBox.Show("Эта комплектующая уже добавлена в сборку.", "Сборка ПК",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (assemblyPart.parttypeid == part.parttypeid)
                {
                    string typeName = part.parttype_ == null ? "этого типа" : part.parttype_.name;
                    MessageBox.Show("В сборке уже есть комплектующая типа «" + typeName + "».", "Сборка ПК",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var cpu = part.cpu_ != null ? part.cpu_ : assemblyPart.cpu_;
                var mb = part.motherboard_ != null ? part.motherboard_ : assemblyPart.motherboard_;
                var cooler  = part.processorcooler_ != null ? part.processorcooler_ : assemblyPart.processorcooler_;
                var pccase = part.case_ != null ? part.case_ : assemblyPart.case_;
                var ram = part.ram_ != null ? part.ram_ : assemblyPart.ram_;
                var psu = part.powersupply_ != null ? part.powersupply_ : assemblyPart.powersupply_;
                var gpu = part.gpu_ != null ? part.gpu_ : assemblyPart.gpu_;

                if (cpu != null && mb != null && cpu.socketid != mb.socketid)
                {
                    MessageBox.Show("Процессор и материнская плата имеют несовместимые сокеты.", "Сборка ПК",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (cpu != null && cooler != null && !cooler.socketprocessorcooler_.Any(s => s.socketid == cpu.socketid))
                {
                    MessageBox.Show("Процессор и кулер имеют несовместимые сокеты.", "Сборка ПК",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (cooler != null && mb != null && !cooler.socketprocessorcooler_.Any(s => s.socketid == mb.socketid))
                {
                    MessageBox.Show("Кулер и материнская плата имеют несовместимые сокеты.", "Сборка ПК",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if  (mb != null && pccase != null && !pccase.boardformfactorcase_.Any(b => b.formfactorid == mb.formfactorid))
                {
                    MessageBox.Show("Материнская плата и корпус имеют несовместимые форм-факторы.", "Сборка ПК",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (mb != null && ram != null && mb.memorytypeid != ram.memorytypeid)
                {
                    MessageBox.Show("Материнская плата и оперативная память имеют несовместимые типы памяти.", "Сборка ПК",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (psu != null && gpu != null && psu.power < gpu.recommendpower)
                {
                    MessageBox.Show("Блок питания и видеокарта имеют несовместимую мощность.", "Сборка ПК",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
            }

            _assemblyParts.Add(part);
            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            decimal totalPrice = 0;
            foreach (var part in _assemblyParts)
                totalPrice += part.price;

            TotalPriceTextBlock.Text = "Общая стоимость: " + totalPrice.ToString("N0") + " ₽";
        }

        private void RemoveFromAssembly_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;
            var part = button.DataContext as basepart_;
            if (part == null) return;
            _assemblyParts.Remove(part);
            UpdateTotalPrice();
        }
    }
}
