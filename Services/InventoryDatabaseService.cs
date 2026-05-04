using Inventory.Model;
using SQLite;
using System.IO;

namespace Inventory.Services
{
    // створення сервісу для роботи з базою даних SQLite
    public class InventoryDatabaseService
    {
        private readonly SQLiteAsyncConnection database;

        public InventoryDatabaseService()
        {
            var processFullPath = Environment.ProcessPath;
            var appDirectoryPath = Path.GetDirectoryName(processFullPath) ?? Environment.CurrentDirectory;
            var dbPath = Path.Combine(appDirectoryPath, "Inventory.db3");
            this.database = new SQLiteAsyncConnection(dbPath);
        }
        // створення таблиці для зберігання даних про інвентар
        public async Task InitializeAsync()
        {
            await this.database.CreateTableAsync<InventoryItem>();
        }
        //створення методу для отримання всіх елементів інвентарю з бази даних
        public Task<List<InventoryItem>> GetItemsAsync()
        {
            return this.database.Table<InventoryItem>().ToListAsync();
        }
        // створення методу для отримання елемента інвентарю за його ідентифікатором
        public Task<InventoryItem?> GetItemAsync(int id)
        {
            return this.database.Table<InventoryItem>().Where(i => i.Id == id).FirstOrDefaultAsync()!;
        }
        // створення методу для збереження елемента інвентарю в базі даних
        public Task<int> SaveItemAsync(InventoryItem item)
        {
            if (item.Id != 0)
            {
                return this.database.UpdateAsync(item);
            }
            else
            {
                return this.database.InsertAsync(item);
            }
        }
        // створення методу для видалення елемента інвентарю з бази даних
        public Task<int> DeleteItemAsync(InventoryItem item)
        {
            return this.database.DeleteAsync(item);
        }
        // створення методу для видалення всіх елементів інвентарю з бази даних
        public Task<int> DeleteAllAsync()
        {
            return this.database.DeleteAllAsync<InventoryItem>();
        }
        // створення методу для збереження списку елементів інвентарю в базі даних
        public Task<int> SaveItemsAsync(List<InventoryItem> items)
        {
            return this.database.InsertAllAsync(items);
        }
    }
}