using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Inventory.ViewModel;

namespace Inventory.View
{
    public partial class MainTabView : UserControl
    {
        public MainTabView()
        {
            InitializeComponent();
        }

        private void inventoryList_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (e.OriginalSource is not Visual source)
            {
                e.Handled = true;
                return;
            }

            var row = FindParent<DataGridRow>(source);

            if (row == null)
            {
                e.Handled = true;
                return;
            }

            if (DataContext is MainWindowViewModel viewModel && deleteMenuItem != null && editMenuItem != null)
            {
                int selectedCount = viewModel.SelectedInventoryItems?.Count ?? 0;
                
                if (selectedCount > 1)
                {
                    editMenuItem.Visibility = Visibility.Collapsed;
                    deleteMenuItem.Header = $"Delete ({selectedCount} items)";
                }
                else if (selectedCount == 1)
                {
                    editMenuItem.Visibility = Visibility.Visible;
                    deleteMenuItem.Header = "Delete";
                }
                else
                {
                    e.Handled = true;
                }
            }
        }

        private void inventoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is DataGrid dataGrid && DataContext is MainWindowViewModel viewModel)
            {
                viewModel.SelectedInventoryItems = dataGrid.SelectedItems;
            }
        }

        private static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            var parentObject = VisualTreeHelper.GetParent(child);

            if (parentObject == null)
            {
                return null!;
            }

            if (parentObject is T parent)
            {
                return parent;
            }

            return FindParent<T>(parentObject);
        }
    }
}
