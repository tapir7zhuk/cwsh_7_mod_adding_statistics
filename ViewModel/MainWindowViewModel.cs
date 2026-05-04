using Inventory.Model;
using Inventory.Model.Utils;
using Inventory.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace Inventory.ViewModel
{
    // створення класу MainWindowViewModel, який використовуватиметься для управління даними та логікою головного вікна програми
    class MainWindowViewModel : INotifyPropertyChanged
    {
        #region Fields 
        private readonly List<InventoryItem> InventoryItems = new List<InventoryItem>();
        private readonly InventoryDatabaseService databaseService;
        private readonly ExcelImportExportService excelService;
        private int searchByState;
        private string searchInput = string.Empty;
        private string searchButtonName = string.Empty;
        private readonly StatisticsService statisticsService;

        public ObservableCollection<InventoryItem> FilteredInventoryItems { get; set; } = new ObservableCollection<InventoryItem>();
        public InventoryItem SelectedInventoryItem { get; set; } = new InventoryItem();
        public System.Collections.IList? SelectedInventoryItems { get; set; }
        public ObservableCollection<RoomStat> AllRoomStats { get; set; } = new();
        public ObservableCollection<RoomStat> Top5RoomsByPrice { get; set; } = new();
        public ObservableCollection<EmployeeStat> Top5EmployeesByCount { get; set; } = new();
        #endregion

        #region PropertyChanged
        public string SearchInput
        {
            get
            {
                return this.searchInput;
            }
            set
            {
                if (this.searchInput == value)
                    return;

                this.searchInput = value;
                this.OnPropertyChanged(nameof(this.SearchInput));

                this.FilterInventoryItems();

                if (this.SearchInput.Trim().Length > 0)
                {
                    this.SearchButtonName = "Clear";
                }
                else
                {
                    this.SearchButtonName = "Search";
                }
            }
        }

        public int SearchByState
        {
            get
            {
                return this.searchByState;
            }
            set
            {
                if (this.searchByState == value)
                    return;

                this.searchByState = value;
                this.OnPropertyChanged(nameof(this.SearchByState));
            }
        }

        public string SearchButtonName
        {
            get
            {
                return this.searchButtonName;
            }
            set
            {
                if (this.searchButtonName == value)
                    return;

                this.searchButtonName = value;
                this.OnPropertyChanged(nameof(this.SearchButtonName));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged is null)
                return;

            this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        #region Commands
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand DeleteMultipleCommand { get; set; }
        public ICommand SearchCommand { get; set; }
        public ICommand SearchClearCommand { get; set; }
        public ICommand ImportCommand { get; set; }
        public ICommand ExportCommand { get; set; }
        #endregion

        public MainWindowViewModel()
        {
            this.searchButtonName = "Search";
            this.searchInput = string.Empty;
            this.SearchByState = 1;
            this.SelectedInventoryItem = new InventoryItem();

            this.AddCommand = new RelayCommand(this.AddCommandExecuted);
            this.EditCommand = new RelayCommand(this.EditCommandExecuted, this.EditCommandCanExecute);
            this.DeleteCommand = new RelayCommand(this.DeleteCommandExecuted, this.DeleteCommandCanExecute);
            this.DeleteMultipleCommand = new RelayCommand(this.DeleteMultipleCommandExecuted, this.DeleteMultipleCommandCanExecute);
            this.SearchCommand = new RelayCommand(this.SearchCommandExecuted);
            this.SearchClearCommand = new RelayCommand(this.SearchClearCommandExecuted);
            this.ImportCommand = new RelayCommand(this.ImportCommandExecuted, this.ImportCommandCanExecute);
            this.ExportCommand = new RelayCommand(this.ExportCommandExecuted, this.ExportCommandCanExecute);

            this.databaseService = new InventoryDatabaseService();
            this.excelService = new ExcelImportExportService();
            this.statisticsService = new StatisticsService();
            Task.Run(async () => await this.InitializeDatabaseAsync());
        }

        // створення методів для обробки команд, які будуть викликатися при взаємодії користувача з інтерфейсом
        #region Commands Executed
        private void AddCommandExecuted(object? obj)
        {
            InventoryWindow? iw = null;

            Action<InventoryItem> onOk = async (item) =>
            {
                item.InventoryNumber = item.InventoryNumber.Trim();
                item.Name = item.Name.Trim();
                item.SerialNumber = item.SerialNumber.Trim();
                item.Location = item.Location.Trim();
                item.Responsible = item.Responsible.Trim();
                item.Contacts = item.Contacts.Trim();
                item.Comment = item.Comment.Trim();

                await this.databaseService.SaveItemAsync(item);

                this.InventoryItems.Add(item);
                this.FilterInventoryItems();
                iw?.Close();
            };

            Action onCancel = () =>
            {
                iw?.Close();
            };

            InventoryViewModel inventoryViewModel = new InventoryViewModel(new InventoryItem(), onOk, onCancel);
            iw = new InventoryWindow(inventoryViewModel);
            iw.ShowDialog();
        }
        // створення методу для обробки команди редагування, який буде відкривати вікно редагування та зберігати зміни в базі даних при підтвердженні
        private void EditCommandExecuted(object? obj)
        {
            InventoryWindow? iw = null;

            Action<InventoryItem> onOk = async (editedItem) =>
            {
                if (this.SelectedInventoryItem != null)
                {
                    this.SelectedInventoryItem.InventoryNumber = editedItem.InventoryNumber.Trim();
                    this.SelectedInventoryItem.Name = editedItem.Name.Trim();
                    this.SelectedInventoryItem.SerialNumber = editedItem.SerialNumber.Trim();
                    this.SelectedInventoryItem.Location = editedItem.Location.Trim();
                    this.SelectedInventoryItem.Responsible = editedItem.Responsible.Trim();
                    this.SelectedInventoryItem.Contacts = editedItem.Contacts.Trim();
                    this.SelectedInventoryItem.Comment = editedItem.Comment.Trim();
                    this.SelectedInventoryItem.Price = editedItem.Price;

                    await this.databaseService.SaveItemAsync(this.SelectedInventoryItem);
                }

                iw?.Close();
            };

            Action onCancel = () =>
            {
                iw?.Close();
            };

            InventoryViewModel inventoryViewModel = new InventoryViewModel(this.SelectedInventoryItem!, onOk, onCancel);
            iw = new InventoryWindow(inventoryViewModel);
            iw.ShowDialog();
        }
        // створення методу для обробки команди видалення, який буде запитувати підтвердження у користувача і видаляти елемент з бази даних та колекцій при підтвердженні
        private void DeleteCommandExecuted(object? obj)
        {
            string messageBoxText = "Are you sure you want to delete the selected item?";
            string caption = "Confirm deletion";

            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxResult result = MessageBox.Show(messageBoxText, caption, button, icon);

            if (result == MessageBoxResult.Yes)
            {
                if (this.SelectedInventoryItem != null)
                {
                    Task.Run(async () => await this.databaseService.DeleteItemAsync(this.SelectedInventoryItem));

                    this.InventoryItems.Remove(this.SelectedInventoryItem);
                    this.FilteredInventoryItems.Remove(this.SelectedInventoryItem);
                }
            }
        }
        // створення методу для обробки команди множинного видалення, який буде запитувати підтвердження у користувача і видаляти вибрані елементи з бази даних та колекцій при підтвердженні
        private void DeleteMultipleCommandExecuted(object? obj)
        {
            if (this.SelectedInventoryItems == null || this.SelectedInventoryItems.Count == 0)
                return;

            var itemsToDelete = new List<InventoryItem>();
            foreach (var item in this.SelectedInventoryItems)
            {
                if (item is InventoryItem inventoryItem)
                {
                    itemsToDelete.Add(inventoryItem);
                }
            }

            if (itemsToDelete.Count == 0)
                return;

            string messageBoxText;
            if (itemsToDelete.Count == 1)
            {
                messageBoxText = "Are you sure you want to delete the selected item?";
            }
            else
            {
                messageBoxText = $"Are you sure you want to delete {itemsToDelete.Count} items?";
            }
            // створення повідомлення для підтвердження видалення, яке буде відображати кількість вибраних елементів і запитувати підтвердження у користувача перед видаленням
            string caption = "Confirm deletion";
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxResult result = MessageBox.Show(messageBoxText, caption, button, icon);

            if (result == MessageBoxResult.Yes)
            {
                Task.Run(async () =>
                {
                    foreach (var item in itemsToDelete)
                    {
                        await this.databaseService.DeleteItemAsync(item);
                    }
                });

                foreach (var item in itemsToDelete)
                {
                    this.InventoryItems.Remove(item);
                    this.FilteredInventoryItems.Remove(item);
                }
            }
        }

        private void SearchCommandExecuted(object? obj)
        {
            this.FilterInventoryItems();
        }

        private void SearchClearCommandExecuted(object? obj)
        {
            if (this.SearchInput.Length > 0)
            {
                this.SearchInput = string.Empty;
                this.ReloadData();
            }
        }
        // створення методів для обробки команд пошуку та очищення пошуку, які будуть фільтрувати колекцію відображуваних елементів на основі введеного користувачем тексту та обраного критерію пошуку
        private void ImportCommandExecuted(object? obj)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx;*.xls",
                Title = "Select Excel file to import"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    var filePath = openFileDialog.FileName;

                    var importedItems = this.excelService.ImportFromExcel(filePath);

                    if (importedItems.Count == 0)
                    {
                        MessageBox.Show("No valid data found in the Excel file.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    Task.Run(async () =>
                    {
                        await this.databaseService.SaveItemsAsync(importedItems);

                        await this.LoadDataFromDatabaseAsync();

                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            MessageBox.Show($"Successfully imported {importedItems.Count} items from Excel file.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        });
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error importing file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        // створення методу для обробки команди імпорту, який буде відкривати діалог вибору файлу, імпортувати дані з обраного Excel файлу та зберігати їх у базі даних, а також оновлювати відображувану колекцію елементів
        private void ExportCommandExecuted(object? obj)
        {
            var saveFileDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                Title = "Save Excel file",
                FileName = $"Inventory_Export_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    var filePath = saveFileDialog.FileName;

                    var itemsToExport = this.FilteredInventoryItems.ToList();

                    if (itemsToExport.Count == 0)
                    {
                        MessageBox.Show("No data to export.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    this.excelService.ExportToExcel(itemsToExport, filePath);

                    MessageBox.Show($"Successfully exported {itemsToExport.Count} items to Excel file.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        #endregion

        #region Commands CanExecute
        private bool EditCommandCanExecute(object? obj)
        {
            return this.SelectedInventoryItem != null;
        }

        private bool DeleteCommandCanExecute(object? obj)
        {
            return this.SelectedInventoryItem != null;
        }

        private bool DeleteMultipleCommandCanExecute(object? obj)
        {
            return this.SelectedInventoryItems != null && this.SelectedInventoryItems.Count > 0;
        }

        private bool ImportCommandCanExecute(object? obj)
        {
            return true;
        }

        private bool ExportCommandCanExecute(object? obj)
        {
            return this.FilteredInventoryItems != null && this.FilteredInventoryItems.Count > 0;
        }
        #endregion

        #region Methods
        private async Task InitializeDatabaseAsync()
        {
            await this.databaseService.InitializeAsync();
            await this.LoadDataFromDatabaseAsync();
        }

        private async Task LoadDataFromDatabaseAsync()
        {
            var items = await this.databaseService.GetItemsAsync();

            Application.Current.Dispatcher.Invoke(() =>
            {
                this.InventoryItems.Clear();

                foreach (var item in items)
                {
                    this.InventoryItems.Add(item);
                }

                this.ReloadData();
            });
        }

        private void ReloadData()
        {
            if (this.FilteredInventoryItems == null || this.InventoryItems == null)
            {
                return;
            }

            this.FilteredInventoryItems.Clear();

            foreach (var item in this.InventoryItems)
            {
                this.FilteredInventoryItems.Add(item);
            }

            this.RefreshStatistics(); // ← СЮДИ, в самому кінці
        }

        //оновлення статистики на основі поточного списку елементів
        private void RefreshStatistics()
        {
            this.AllRoomStats.Clear();
            foreach (var item in this.statisticsService.GetAllRooms(this.InventoryItems))
                this.AllRoomStats.Add(item);

            this.Top5RoomsByPrice.Clear();
            foreach (var item in this.statisticsService.GetTop5RoomsByPrice(this.InventoryItems))
                this.Top5RoomsByPrice.Add(item);

            this.Top5EmployeesByCount.Clear();
            foreach (var item in this.statisticsService.GetTop5EmployeesByCount(this.InventoryItems))
                this.Top5EmployeesByCount.Add(item);
        }

        private void FilterInventoryItems()
        {
            if (string.IsNullOrWhiteSpace(this.SearchInput))
            {
                this.ReloadData();
                return;
            }

            IEnumerable<InventoryItem> filteredItems = this.InventoryItems;

            switch (this.SearchByState)
            {
                case 0:
                    filteredItems = filteredItems.Where(item => item.InventoryNumber.Contains(this.SearchInput, StringComparison.OrdinalIgnoreCase));
                    break;
                case 1:
                    filteredItems = filteredItems.Where(item => item.Name.Contains(this.SearchInput, StringComparison.OrdinalIgnoreCase));
                    break;
                case 2:
                    filteredItems = filteredItems.Where(item => item.SerialNumber.Contains(this.SearchInput, StringComparison.OrdinalIgnoreCase));
                    break;
                case 3:
                    filteredItems = filteredItems.Where(item => item.Responsible.Contains(this.SearchInput, StringComparison.OrdinalIgnoreCase));
                    break;
                case 4:
                    filteredItems = filteredItems.Where(item => item.Comment.Contains(this.SearchInput, StringComparison.OrdinalIgnoreCase));
                    break;
                    case 5:
    filteredItems = filteredItems.Where(item => item.Price.ToString().Contains(this.SearchInput, StringComparison.OrdinalIgnoreCase));
    break;
                default:
                    break;
            }

            this.FilteredInventoryItems.Clear();

            foreach (var item in filteredItems)
            {
                this.FilteredInventoryItems.Add(item);
            }
        }
        #endregion
    }
}
