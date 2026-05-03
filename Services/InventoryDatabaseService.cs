using Inventory.Model;
using SQLite;
using System.IO;

namespace Inventory.Services
{
    //создание сервиса для работы с базой данных SQLite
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
        //создание таблицы для хранения данных об инвентаре
        public async Task InitializeAsync()
        {
            await this.database.CreateTableAsync<InventoryItem>();
        }
        //создание метода для получения всех элементов инвентаря из базы данных
        public Task<List<InventoryItem>> GetItemsAsync()
        {
            return this.database.Table<InventoryItem>().ToListAsync();
        }
        //создание метода для получения элемента инвентаря по его идентификатору
        public Task<InventoryItem?> GetItemAsync(int id)
        {
            return this.database.Table<InventoryItem>().Where(i => i.Id == id).FirstOrDefaultAsync()!;
        }
        //создание метода для сохранения элемента инвентаря в базе данных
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
        //создание метода для удаления элемента инвентаря из базы данных
        public Task<int> DeleteItemAsync(InventoryItem item)
        {
            return this.database.DeleteAsync(item);
        }
        //создание метода для удаления всех элементов инвентаря из базы данных
        public Task<int> DeleteAllAsync()
        {
            return this.database.DeleteAllAsync<InventoryItem>();
        }
        //создание метода для сохранения списка элементов инвентаря в базе данных
        public Task<int> SaveItemsAsync(List<InventoryItem> items)
        {
            return this.database.InsertAllAsync(items);
        }
    }
}