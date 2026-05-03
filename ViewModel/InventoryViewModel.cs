using Inventory.Model;
using Inventory.Model.Utils;
using System.ComponentModel;
using System.Windows.Input;

namespace Inventory.ViewModel
{
    public class InventoryViewModel : INotifyPropertyChanged
    {
        public InventoryItem Item { get; set; }
        private string title = string.Empty;
        private string okButtonName = string.Empty;

        #region PropertyChanged
        public string Title
        {
            get
            {
                return this.title;
            }
            set
            {
                if (this.title != value)
                {
                    this.title = value;
                    this.OnPropertyChanged(nameof(this.Title));
                }
            }
        }

        public string OkButtonName
        {
            get
            {
                return this.okButtonName;
            }
            set
            {
                if (this.okButtonName != value)
                {
                    this.okButtonName = value;
                    this.OnPropertyChanged(nameof(this.OkButtonName));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        #endregion

        #region Actions
        private readonly Action<InventoryItem> onOk;
        private readonly Action onCancel;
        #endregion

        #region Commands
        public ICommand OkCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        #endregion

        public InventoryViewModel(InventoryItem item, Action<InventoryItem> onOk, Action onCancel)
        {
            this.title = String.Empty;
            this.okButtonName = "Ok";
            this.Item = item.Clone();

            this.onOk = onOk;
            this.onCancel = onCancel;
            this.OkCommand = new RelayCommand(this.OkCommandExecuted, this.OkCommandCanExecute);
            this.CancelCommand = new RelayCommand(this.CancelCommandExecuted);

            if (item.Id > 0)
            {
                this.Title = "Edit inventory item";
                this.OkButtonName = "Edit";
            }
            else
            {
                this.Title = "Add inventory item";
                this.OkButtonName = "Add";
            }
        }

        private void OkCommandExecuted(object? obj)
        {
            this.onOk?.Invoke(this.Item);
        }

        private bool OkCommandCanExecute(object? obj)
        {
            return !string.IsNullOrWhiteSpace(this.Item.Name);
        }

        private void CancelCommandExecuted(object? obj)
        {
            this.onCancel?.Invoke();
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged is null)
            {
                return;
            }

            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}