using System.Globalization;

namespace Tyuiu.AytuvarovTK.Sprint7.V10.Lib
{
    
    // Здесь записаны все основные поля, которые нужны по ТЗ
    public record Order_ATK(
        string CustomerLastName,   // фамилия клиента
        string CustomerFirstName,  // имя клиента
        string CustomerMiddleName, // отчество клиента
        string AccountNumber,      // номер счета
        string Address,            // адрес
        string Phone,              // телефон
        string OrderNumber,        // номер заказа
        DateOnly ExecutionDate,    // дата исполнения
        string ProductName,        // название товара
        int Quantity,              // количество товара
        decimal UnitPrice          // цена за единицу
    )
    {
        // Доп. поле только для чтения: стоимость заказа = цена * количество
        public decimal OrderCost => UnitPrice * Quantity;
    }

    public class DataService_ATK
    {
        // Разделитель в CSV. 
        private const char Separator = ',';

        // Метод читает все строки из CSV и превращает их в список заказов
        public List<Order_ATK> LoadFromCsv(string path)
        {
            var result = new List<Order_ATK>(); // сюда буду лететь заказы

            // Если файла нет – просто возвращается пустой список
            if (!File.Exists(path)) return result;

            using var reader = new StreamReader(path);
            string? line; // переменная для текущей строки
            bool headerSkipped = false; // чтобы один раз пропустить шапку файла

            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue; 

                // Если попалась строка с названиями колонок – пропускаю её
                if (!headerSkipped && line.Contains("CustomerLastName") && line.Contains("OrderNumber"))
                {
                    headerSkipped = true;
                    continue;
                }

                // Разбиваю строку на кусочки с учётом кавычек
                var parts = SplitCsv(line);

                // Проверяю, что колонок достаточно
                if (parts.Length < 11) continue;

                // Стараюсь аккуратно распарсить дату, количество и цену
                if (!DateOnly.TryParse(parts[7], out var date)) continue;
                if (!int.TryParse(parts[9], NumberStyles.Integer, CultureInfo.InvariantCulture, out var qty)) continue;
                if (!decimal.TryParse(parts[10], NumberStyles.Number, CultureInfo.InvariantCulture, out var price)) continue;

                // Если всё получилось – добавляю заказ в список
                result.Add(new Order_ATK(
                    parts[0], parts[1], parts[2], parts[3], parts[4], parts[5], parts[6], date, parts[8], qty, price));
            }

            return result; // возвращаю результат
        }

        // Метод сохраняет список заказов в CSV-файл
        public void SaveToCsv(string path, IEnumerable<Order_ATK> orders, bool includeHeader = true)
        {
            using var writer = new StreamWriter(path, false); // false – чтобы перезаписать файл

            // Пишу шапку (названия колонок), если нужно
            if (includeHeader)
            {
                writer.WriteLine(string.Join(Separator, new[]
                {
                    "CustomerLastName","CustomerFirstName","CustomerMiddleName","AccountNumber","Address","Phone",
                    "OrderNumber","ExecutionDate","ProductName","Quantity","UnitPrice"
                }));
            }

            // Прохожусь по всем заказам и пишу их в файл
            foreach (var o in orders)
            {
                writer.WriteLine(string.Join(Separator, new[]
                {
                    Escape(o.CustomerLastName),
                    Escape(o.CustomerFirstName),
                    Escape(o.CustomerMiddleName),
                    Escape(o.AccountNumber),
                    Escape(o.Address),
                    Escape(o.Phone),
                    Escape(o.OrderNumber),
                    // дату пишу в формате ГГГГ-ММ-ДД – так удобно читать программам
                    o.ExecutionDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    Escape(o.ProductName),
                    o.Quantity.ToString(CultureInfo.InvariantCulture),
                    o.UnitPrice.ToString(CultureInfo.InvariantCulture)
                }));
            }
        }

        // Простой поиск по ФИО (я ищу в трёх полях)
        public IEnumerable<Order_ATK> SearchByCustomer(string query, IEnumerable<Order_ATK> source)
        {
            if (string.IsNullOrWhiteSpace(query)) return source; // если строки нет – ничего не меняю
            query = query.Trim();

            // Contains с игнорированием регистра – удобный способ
            return source.Where(o =>
                o.CustomerLastName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                o.CustomerFirstName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                o.CustomerMiddleName.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        // Фильтр по диапазону дат (оба края необязательные)
        public IEnumerable<Order_ATK> FilterByDateRange(DateOnly? from, DateOnly? to, IEnumerable<Order_ATK> source)
        {
            return source.Where(o =>
                (!from.HasValue || o.ExecutionDate >= from.Value) &&
                (!to.HasValue || o.ExecutionDate <= to.Value));
        }

        // Сортировка по разным полям. По умолчанию – по номеру заказа.
        public IEnumerable<Order_ATK> Sort(IEnumerable<Order_ATK> source, string field, bool ascending = true)
        {
            IOrderedEnumerable<Order_ATK> ordered = field switch
            {
                nameof(Order_ATK.ExecutionDate) => ascending ? source.OrderBy(o => o.ExecutionDate) : source.OrderByDescending(o => o.ExecutionDate),
                nameof(Order_ATK.UnitPrice)     => ascending ? source.OrderBy(o => o.UnitPrice)     : source.OrderByDescending(o => o.UnitPrice),
                nameof(Order_ATK.Quantity)      => ascending ? source.OrderBy(o => o.Quantity)      : source.OrderByDescending(o => o.Quantity),
                nameof(Order_ATK.OrderCost)     => ascending ? source.OrderBy(o => o.OrderCost)     : source.OrderByDescending(o => o.OrderCost),
                nameof(Order_ATK.CustomerLastName) => ascending ? source.OrderBy(o => o.CustomerLastName) : source.OrderByDescending(o => o.CustomerLastName),
                _ => ascending ? source.OrderBy(o => o.OrderNumber) : source.OrderByDescending(o => o.OrderNumber)
            };
            return ordered;
        }

        // Небольшая статистика по стоимости заказов
        public (int Count, decimal SumCost, decimal AvgCost, decimal MinCost, decimal MaxCost) GetStats(IEnumerable<Order_ATK> source)
        {
            var list = source.ToList(); // чтобы не пересчитывать по несколько раз
            int count = list.Count; // сколько всего заказов
            decimal sum = list.Sum(o => o.OrderCost); // сумма стоимостей
            decimal avg = count == 0 ? 0 : sum / count; // среднее значение
            decimal min = count == 0 ? 0 : list.Min(o => o.OrderCost); // минимум
            decimal max = count == 0 ? 0 : list.Max(o => o.OrderCost); // максимум
            return (count, sum, avg, min, max);
        }

        // Вспомогательная функция: аккуратно разбить строку CSV с кавычками
        private static string[] SplitCsv(string line)
        {
            var values = new List<string>(); // сюда складываю кусочки
            bool inQuotes = false; // флаг – сейчас внутри кавычек или нет
            var current = new System.Text.StringBuilder(); // текущий кусочек

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    // Если две кавычки подряд – это экранированная кавычка
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++; // пропускаю вторую кавычку
                    }
                    else
                    {
                        inQuotes = !inQuotes; // переключаю режим
                    }
                }
                else if (c == Separator && !inQuotes)
                {
                    // Если запятая и мы не внутри кавычек – завершаю текущий кусочек
                    values.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    // Обычный символ просто добавляю
                    current.Append(c);
                }
            }

            // Добавляю последний кусочек (если он есть)
            values.Add(current.ToString());
            return values.ToArray();
        }

        // Функция, которая оборачивает текст в кавычки, если нужно
        private static string Escape(string value)
        {
            // Если есть кавычки, запятые или перенос строки – экранирую
            if (value.Contains('"') || value.Contains(',') || value.Contains('\n'))
            {
                return '"' + value.Replace("\"", "\"\"") + '"';
            }
            return value;
        }
    }
}
