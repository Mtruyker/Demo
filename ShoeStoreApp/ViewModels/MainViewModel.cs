using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using ShoeStoreApp.Models;
using ShoeStoreApp.Data;
using System.Data;
using System.Windows;

namespace ShoeStoreApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _userRole;
        public string UserRole
        {
            get => _userRole;
            set
            {
                _userRole = value;
                OnPropertyChanged(nameof(UserRole));
                OnPropertyChanged(nameof(IsAdminOrManager));
                OnPropertyChanged(nameof(IsManagerOrAdmin));
            }
        }

        public bool IsAdminOrManager => UserRole == "Администратор" || UserRole == "Менеджер";
        public bool IsManagerOrAdmin => UserRole == "Администратор" || UserRole == "Менеджер"; // Для кнопок внизу

        private ObservableCollection<Product> _products = new ObservableCollection<Product>();
        public ObservableCollection<Product> Products
        {
            get => _products;
            set
            {
                _products = value;
                OnPropertyChanged(nameof(Products));
            }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                ApplyFiltersAndSorting();
                OnPropertyChanged(nameof(SearchText));
            }
        }

        public ObservableCollection<string> SortOptions { get; } = new ObservableCollection<string>
        {
            "Без сортировки",
            "По возрастанию цены",
            "По убыванию цены"
        };

        private string _selectedSortOption = "Без сортировки";
        public string SelectedSortOption
        {
            get => _selectedSortOption;
            set
            {
                _selectedSortOption = value;
                ApplyFiltersAndSorting();
                OnPropertyChanged(nameof(SelectedSortOption));
            }
        }

        public ObservableCollection<string> DiscountFilters { get; } = new ObservableCollection<string>
        {
            "Все скидки",
            "0-9%",
            "10-14%",
            "15% и более"
        };

        private string _selectedDiscountFilter = "Все скидки";
        public string SelectedDiscountFilter
        {
            get => _selectedDiscountFilter;
            set
            {
                _selectedDiscountFilter = value;
                ApplyFiltersAndSorting();
                OnPropertyChanged(nameof(SelectedDiscountFilter));
            }
        }

        private ObservableCollection<Product> _allProducts = new ObservableCollection<Product>();

        public ICommand ResetFiltersCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel(string userRole)
        {
            UserRole = userRole;
            LoadProducts();
            ResetFiltersCommand = new RelayCommand(ResetFilters);
            LogoutCommand = new RelayCommand(Logout);
        }

        private void LoadProducts()
        {
            try
            {
                // ВАЖНО: Обращение к столбцам по их именам в БД, которые мы задали в кавычках
                string sql = "SELECT \"Article\", \"Name\", \"Unit\", \"Price\", \"Supplier\", \"Manufacturer\", \"Category\", \"Discount\", \"QuantityInStock\", \"Description\", \"Photo\" FROM \"Product\"";
                DataTable dt = DbContext.ExecuteQuery(sql);

                _allProducts.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    _allProducts.Add(new Product
                    {
                        Article = row["Article"].ToString() ?? string.Empty,
                        Name = row["Name"].ToString() ?? string.Empty,
                        Unit = row["Unit"].ToString() ?? string.Empty,
                        Price = row["Price"] != DBNull.Value ? Convert.ToDecimal(row["Price"]) : 0,
                        Supplier = row["Supplier"].ToString() ?? string.Empty,
                        Manufacturer = row["Manufacturer"].ToString() ?? string.Empty,
                        Category = row["Category"].ToString() ?? string.Empty,
                        Discount = row["Discount"] != DBNull.Value ? Convert.ToInt32(row["Discount"]) : 0,
                        QuantityInStock = row["QuantityInStock"] != DBNull.Value ? Convert.ToInt32(row["QuantityInStock"]) : 0,
                        Description = row["Description"].ToString() ?? string.Empty,
                        Photo = row["Photo"].ToString() ?? string.Empty
                    });
                }
                
                ApplyFiltersAndSorting();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }

        private void ApplyFiltersAndSorting()
        {
            var filteredProducts = _allProducts.AsEnumerable();

            // 1. Фильтрация по поиску (для всех ролей)
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filteredProducts = filteredProducts.Where(p =>
                    p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Manufacturer.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Supplier.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }

            // 2. Фильтрация по скидке (для всех ролей, кроме Гостя)
            if (UserRole != "Гость" && SelectedDiscountFilter != "Все скидки")
            {
                int minDiscount = 0;
                int maxDiscount = 100;

                if (SelectedDiscountFilter == "0-9%")
                {
                    minDiscount = 0;
                    maxDiscount = 9;
                }
                else if (SelectedDiscountFilter == "10-14%")
                {
                    minDiscount = 10;
                    maxDiscount = 14;
                }
                else if (SelectedDiscountFilter == "15% и более")
                {
                    minDiscount = 15;
                    maxDiscount = 100;
                }

                filteredProducts = filteredProducts.Where(p => p.Discount >= minDiscount && p.Discount <= maxDiscount);
            }
            
            // 3. Сортировка (для всех ролей, кроме Гостя)
            if (UserRole != "Гость")
            {
                if (SelectedSortOption == "По возрастанию цены")
                {
                    filteredProducts = filteredProducts.OrderBy(p => p.Price);
                }
                else if (SelectedSortOption == "По убыванию цены")
                {
                    filteredProducts = filteredProducts.OrderByDescending(p => p.Price);
                }
            }

            // Обновление коллекции Products
            Products.Clear();
            foreach (var product in filteredProducts)
            {
                Products.Add(product);
            }
        }

        private void ResetFilters()
        {
            SearchText = string.Empty;
            SelectedSortOption = "Без сортировки";
            SelectedDiscountFilter = "Все скидки";
            ApplyFiltersAndSorting();
        }

        private void Logout()
        {
            // Логика выхода
            var loginWindow = new Views.LoginWindow();
            loginWindow.Show();
            Application.Current.Windows.OfType<Views.MainWindow>().FirstOrDefault()?.Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Вспомогательный класс для команд
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public event EventHandler? CanExecuteChanged;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute();

        public void Execute(object? parameter) => _execute();

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
