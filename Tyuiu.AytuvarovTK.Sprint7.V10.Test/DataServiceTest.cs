using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.AytuvarovTK.Sprint7.V10.Lib;
using System;
using System.Collections.Generic;
using System.IO;

namespace Tyuiu.AytuvarovTK.Sprint7.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void SaveAndLoadCsv_ShouldRoundtrip()
        {
            var orders = new List<Order_ATK>
            {
                new("Иванов","Иван","Иванович","ACC123","Адрес 1","+7-900-000-00-01","ORD-001", new DateOnly(2024,12,1), "Товар A", 2, 100.50m),
                new("Петров","Петр","Петрович","ACC456","Адрес 2","+7-900-000-00-02","ORD-002", new DateOnly(2024,12,2), "Товар B", 1, 200m)
            };
            var svc = new DataService_ATK();
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".csv");
            try
            {
                svc.SaveToCsv(path, orders);
                var loaded = svc.LoadFromCsv(path);
                Assert.AreEqual(orders.Count, loaded.Count);
                Assert.AreEqual(orders[0].CustomerLastName, loaded[0].CustomerLastName);
                Assert.AreEqual(orders[0].OrderCost, loaded[0].OrderCost);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }
    }
}
