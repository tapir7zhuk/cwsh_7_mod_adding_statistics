using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventory.Model;

namespace Inventory.Services
{
    //DTO для таблиці кабінетів
    public class RoomStat
    {
        public int Rank { get; set; }
        public string Location { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal TotalPrice { get; set; }
    }

    //DTO для таблиці співробітників
    public class EmployeeStat
    {
        public int Rank { get; set; }
        public string Responsible { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    //створення сервісу для обрахунку статистики по кабінетах і співробітниках
    public class StatisticsService
    {
        //допоміжний метод для нормалізації рядків
        private static string Norm(string? s)
        {
            return string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();
        }

        //отримання статистики по всіх кабінетах
        public List<RoomStat> GetAllRooms(IEnumerable<InventoryItem> items)
        {
            return items
                .GroupBy(i => Norm(i.Location))
                .Select(g => new RoomStat
                {
                    Location = g.Key,
                    Count = g.Count(),
                    TotalPrice = g.Sum(i => i.Price)
                })
                .OrderBy(r => r.Location)
                .ToList();
        }

        //отримання топ-5 кабінетів за загальною вартістю техніки
        public List<RoomStat> GetTop5RoomsByPrice(IEnumerable<InventoryItem> items)
        {
            return items
                .GroupBy(i => Norm(i.Location))
                .Select(g => new RoomStat
                {
                    Location = g.Key,
                    Count = g.Count(),
                    TotalPrice = g.Sum(i => i.Price)
                })
                .OrderByDescending(r => r.TotalPrice)
                .Take(5)
                .Select((r, idx) => { r.Rank = idx + 1; return r; })
                .ToList();
        }

        //отримання топ-5 відповідальних за кількістю техніки на балансі
        public List<EmployeeStat> GetTop5EmployeesByCount(IEnumerable<InventoryItem> items)
        {
            return items
                .GroupBy(i => Norm(i.Responsible))
                .Select(g => new EmployeeStat
                {
                    Responsible = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(e => e.Count)
                .Take(5)
                .Select((e, idx) => { e.Rank = idx + 1; return e; })
                .ToList();
        }
    }
}