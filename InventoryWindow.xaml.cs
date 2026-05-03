using Inventory.ViewModel;
using System.Windows;

namespace Inventory
{
    public partial class InventoryWindow : Window
    {
        public InventoryWindow(InventoryViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
        }
    }
}
