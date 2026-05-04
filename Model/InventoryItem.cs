using SQLite;
using System.ComponentModel;

namespace Inventory.Model
{
    public class InventoryItem : ICloneable, INotifyPropertyChanged
    {
        private int id;
        private string inventoryNumber = string.Empty;
        private string name = string.Empty;
        private string serialNumber = string.Empty;
        private string location = string.Empty;
        private string responsible = string.Empty;
        private string contacts = string.Empty;
        private string comment = string.Empty;
        private decimal price; //ціна
        #region Properties
        [PrimaryKey, AutoIncrement]
        public int Id
        {
            get
            {
                return this.id;

            }
            set
            {
                if (this.id == value)
                    return;

                this.id = value;
                this.OnPropertyChanged(nameof(this.Id));

            }
        }

        [NotNull]
        public string InventoryNumber
        {
            get
            {
                return this.inventoryNumber;
            }
            set
            {
                if (this.inventoryNumber == value)
                    return;

                this.inventoryNumber = value;
                this.OnPropertyChanged(nameof(this.InventoryNumber));

            }
        }

        [NotNull]
        public string Name
        {
            get
            {
                return this.name;
            }

            set
            {
                if (this.name == value)
                    return;

                this.name = value;
                this.OnPropertyChanged(nameof(this.Name));

            }
        }

        public string SerialNumber
        {
            get
            {
                return this.serialNumber;
            }
            set
            {
                if (this.serialNumber == value)
                    return;

                this.serialNumber = value;
                this.OnPropertyChanged(nameof(this.SerialNumber));

            }
        }

        public string Location
        {
            get
            {
                return this.location;
            }
            set
            {
                if (this.location == value)
                    return;

                this.location = value;
                this.OnPropertyChanged(nameof(this.Location));

            }
        }

        public string Responsible
        {
            get
            {
                return this.responsible;
            }
            set
            {
                if (this.responsible == value)
                    return;

                this.responsible = value;
                this.OnPropertyChanged(nameof(this.Responsible));

            }
        }

        public string Contacts
        {
            get
            {
                return this.contacts;
            }
            set
            {
                if (this.contacts == value)
                    return;

                this.contacts = value;
                this.OnPropertyChanged(nameof(this.Contacts));

            }
        }

        public string Comment
        {
            get
            {
                return this.comment;
            }
            set
            {
                if (this.comment == value)
                    return;

                this.comment = value;
                this.OnPropertyChanged(nameof(this.Comment));

            }
        }
        public decimal Price
        {
            get
            {
                return this.price;
            }
            set
            {
                if (this.price == value)
                    return;

                this.price = value;
                this.OnPropertyChanged(nameof(this.Price));
            }
        }
        #endregion

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public InventoryItem(string inventoryNumber, string name, string serialNumber, string location, string responsible, string contacts, string comment, decimal price = 0)
        {
            this.InventoryNumber = inventoryNumber;
            this.Name = name;
            this.SerialNumber = serialNumber;
            this.Location = location;
            this.Responsible = responsible;
            this.Contacts = contacts;
            this.Comment = comment;
            this.Price = price;
        }

        public InventoryItem() { }

        public InventoryItem Clone()
        {
            return new InventoryItem
            {
                InventoryNumber = this.InventoryNumber,
                Name = this.Name,
                SerialNumber = this.SerialNumber,
                Location = this.Location,
                Responsible = this.Responsible,
                Contacts = this.Contacts,
                Comment = this.Comment
            };
        }

        object ICloneable.Clone()
        {
            return this.Clone();
        }
    }
}
