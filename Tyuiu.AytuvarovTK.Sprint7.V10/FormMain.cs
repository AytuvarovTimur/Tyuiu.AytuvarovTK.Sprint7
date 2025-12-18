using System.ComponentModel; // для BindingList
using System.Windows.Forms;  // для элементов формы
using Tyuiu.AytuvarovTK.Sprint7.V10.Lib; // моя библиотека с данными

namespace Tyuiu.AytuvarovTK.Sprint7.V10
{
    public partial class FormMain : Form
    {
        // Создаю сервис для работы с CSV-файлом (загрузка/сохранение)
        private readonly DataService_ATK dataService_ATK = new();
        // Источник данных для привязки к таблице (грид)
        private readonly BindingSource bindingOrders_ATK = new();
        // Подсказки при наведении мыши
        private readonly ToolTip toolTip_ATK = new();
        // Запомню путь к текущему файлу CSV, чтобы сохранять в него
        private string? currentCsvPath_ATK;
        // Здесь я храню все заказы, которые загружены или добавлены
        private List<Order_ATK> allOrders_ATK = new();

        // Сопоставление русских названий из комбобокса с свойствами модели
        private readonly Dictionary<string, string> sortFieldMap_ATK = new()
        {
            ["Дата исполнения"] = nameof(Order_ATK.ExecutionDate),
            ["Цена"] = nameof(Order_ATK.UnitPrice),
            ["Количество"] = nameof(Order_ATK.Quantity),
            ["Стоимость"] = nameof(Order_ATK.OrderCost),
            ["Фамилия"] = nameof(Order_ATK.CustomerLastName),
            ["Номер заказа"] = nameof(Order_ATK.OrderNumber)
        };

        // Конструктор формы – тут я настраиваю внешний вид и события
        public FormMain()
        {
            InitializeComponent(); // эта строка создаёт все контролы, которые описаны в дизайнере

            // Немного улучшаю вид: центрирую окно и задаю минимальный размер
            StartPosition = FormStartPosition.CenterScreen; // форма появляется по центру
            MinimumSize = new Size(1000, 600); // чтобы элементы не "ломались" при сильном уменьшении

            // Подключаю обработчики к меню и кнопкам панели инструментов
            menuOpen_ATK.Click += menuOpen_ATK_Click;     // открыть CSV
            menuSave_ATK.Click += menuSave_ATK_Click;     // сохранить CSV
            menuExit_ATK.Click += menuExit_ATK_Click;     // выход
            menuAbout_ATK.Click += menuAbout_ATK_Click;   // о программе
            toolButtonOpen_ATK.Click += menuOpen_ATK_Click; // дублирую на тулбаре
            toolButtonSave_ATK.Click += menuSave_ATK_Click; // дублирую на тулбаре

            // Обработчики кнопок и фильтров
            buttonSearch_ATK.Click += (s, e) => ApplyFiltersAndRefresh_ATK();         // поиск по ФИО
            buttonApplyFilter_ATK.Click += (s, e) => ApplyFiltersAndRefresh_ATK();    // применить фильтры
            buttonClearFilter_ATK.Click += (s, e) => ClearFilters_ATK();              // сбросить фильтры
            comboSortField_ATK.SelectedIndexChanged += (s, e) => ApplyFiltersAndRefresh_ATK(); // сортировка поле
            comboSortOrder_ATK.SelectedIndexChanged += (s, e) => ApplyFiltersAndRefresh_ATK(); // сортировка порядок
            checkFrom_ATK.CheckedChanged += (s, e) => { dateFrom_ATK.Enabled = checkFrom_ATK.Checked; }; // включение даты "с"
            checkTo_ATK.CheckedChanged += (s, e) => { dateTo_ATK.Enabled = checkTo_ATK.Checked; };       // включение даты "по"
            dataGridOrders_ATK.SelectionChanged += (s, e) => FillEditorFromSelection_ATK();              // заполняю редактор при выборе строки

            // Кнопки для работы с одной записью (добавить/изменить/удалить/очистить)
            buttonAdd_ATK.Click += (s, e) => AddOrder_ATK();         // добавить заказ из полей
            buttonUpdate_ATK.Click += (s, e) => UpdateOrder_ATK();   // изменить выбранный
            buttonDelete_ATK.Click += (s, e) => DeleteOrder_ATK();   // удалить выбранный
            buttonClearInputs_ATK.Click += (s, e) => ClearEditor_ATK(); // очистить поля ввода

            // Кнопка для обновления диаграммы
            buttonUpdateChart_ATK.Click += (s, e) => panelChart_ATK.Invalidate(); // перерисовать диаграмму
            panelChart_ATK.Paint += panelChart_ATK_Paint; // здесь я рисую простую гистограмму вручную

            // Настраиваю таблицу со столбцами и связываю её с данными
            InitGridColumns_ATK();

            // Заполняю подсказки – когда наводишь мышкой, видно что делать
            SetupTooltips_ATK();

            // Чуть-чуть цветов (не перебор) – чтобы важные кнопки выделялись
            buttonAdd_ATK.BackColor = Color.Honeydew;       // нежно-зелёный – добавить
            buttonAdd_ATK.FlatStyle = FlatStyle.Flat;       // плоский стиль
            buttonUpdate_ATK.BackColor = Color.AliceBlue;   // нежно-голубой – изменить
            buttonUpdate_ATK.FlatStyle = FlatStyle.Flat;
            buttonDelete_ATK.BackColor = Color.MistyRose;   // нежно-розовый – удалить
            buttonDelete_ATK.FlatStyle = FlatStyle.Flat;

            // По умолчанию даты-фильтры выключены, чтобы не путать пользователя
            dateFrom_ATK.Enabled = checkFrom_ATK.Checked;
            dateTo_ATK.Enabled = checkTo_ATK.Checked;
        }

        // Этот метод настраивает колонки таблицы (что и в каком столбце показывать)
        private void InitGridColumns_ATK()
        {
            dataGridOrders_ATK.AutoGenerateColumns = false; // я сам создам колонки
            dataGridOrders_ATK.Columns.Clear();             // очищаю на всякий случай

            // Ниже я добавляю текстовые колонки и говорю из какого свойства брать данные
            dataGridOrders_ATK.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order_ATK.CustomerLastName), HeaderText = "Фамилия" });
            dataGridOrders_ATK.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order_ATK.CustomerFirstName), HeaderText = "Имя" });
            dataGridOrders_ATK.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order_ATK.CustomerMiddleName), HeaderText = "Отчество" });
            dataGridOrders_ATK.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order_ATK.AccountNumber), HeaderText = "Номер счета" });
            dataGridOrders_ATK.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order_ATK.Address), HeaderText = "Адрес" });
            dataGridOrders_ATK.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order_ATK.Phone), HeaderText = "Телефон" });
            dataGridOrders_ATK.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order_ATK.OrderNumber), HeaderText = "Номер заказа" });
            dataGridOrders_ATK.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order_ATK.ExecutionDate), HeaderText = "Дата исполнения" });
            dataGridOrders_ATK.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order_ATK.ProductName), HeaderText = "Товар" });
            dataGridOrders_ATK.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order_ATK.Quantity), HeaderText = "Кол-во" });
            dataGridOrders_ATK.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order_ATK.UnitPrice), HeaderText = "Цена" });
            dataGridOrders_ATK.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Order_ATK.OrderCost), HeaderText = "Стоимость" });

            // Связываю грид с источником данных (пока пустым)
            bindingOrders_ATK.DataSource = new BindingList<Order_ATK>();
            dataGridOrders_ATK.DataSource = bindingOrders_ATK;
        }

        // В этом методе я навешиваю подсказки на основные элементы
        private void SetupTooltips_ATK()
        {
            toolTip_ATK.SetToolTip(textBoxSearch_ATK, "Введите часть ФИО для поиска по клиенту");
            toolTip_ATK.SetToolTip(buttonSearch_ATK, "Найти по введённому ФИО");
            toolTip_ATK.SetToolTip(buttonApplyFilter_ATK, "Применить фильтры и сортировку");
            toolTip_ATK.SetToolTip(buttonClearFilter_ATK, "Сбросить фильтры и сортировку");
            toolTip_ATK.SetToolTip(buttonAdd_ATK, "Добавить новый заказ из полей выше");
            toolTip_ATK.SetToolTip(buttonUpdate_ATK, "Изменить выбранный заказ значениями из полей");
            toolTip_ATK.SetToolTip(buttonDelete_ATK, "Удалить выделенную строку");
            toolTip_ATK.SetToolTip(buttonUpdateChart_ATK, "Обновить диаграмму суммы по товарам");
            toolTip_ATK.SetToolTip(numericQuantity_ATK, "Кол-во, шт.");
            toolTip_ATK.SetToolTip(numericPrice_ATK, "Цена, рублей за единицу");
        }

        // Этот метод применяет поиск, фильтр по датам и сортировку, а потом обновляет таблицу
        private void ApplyFiltersAndRefresh_ATK()
        {
            IEnumerable<Order_ATK> query = allOrders_ATK; // начинаю с полного списка

            // Поиск по ФИО (если строка не пустая)
            query = dataService_ATK.SearchByCustomer(textBoxSearch_ATK.Text, query);

            // Фильтр по датам (границы включаются галочками)
            DateOnly? from = checkFrom_ATK.Checked ? DateOnly.FromDateTime(dateFrom_ATK.Value.Date) : null;
            DateOnly? to = checkTo_ATK.Checked ? DateOnly.FromDateTime(dateTo_ATK.Value.Date) : null;
            query = dataService_ATK.FilterByDateRange(from, to, query);

            // Сортировка (поле + порядок)
            // Получаю русское название поля из комбобокса
            var russianField = comboSortField_ATK.SelectedItem?.ToString() ?? "Номер заказа";
            // Преобразую в имя свойства модели по словарю
            var field = sortFieldMap_ATK.TryGetValue(russianField, out var mapped)
                ? mapped
                : nameof(Order_ATK.OrderNumber);
            var asc = (comboSortOrder_ATK.SelectedIndex != 1); // если не выбрана "По убыванию", значит по возрастанию
            query = dataService_ATK.Sort(query, field, asc);

            // Обновляю грид и статистику
            var list = query.ToList();
            bindingOrders_ATK.DataSource = new BindingList<Order_ATK>(list);
            dataGridOrders_ATK.DataSource = bindingOrders_ATK;
            UpdateStats_ATK(list);

            // Обновляю диаграмму
            panelChart_ATK.Invalidate();
        }

        // Сброс фильтров и сортировки к исходному виду
        private void ClearFilters_ATK()
        {
            textBoxSearch_ATK.Clear(); // очищаю строку поиска
            checkFrom_ATK.Checked = false; // снимаю галочки дат
            checkTo_ATK.Checked = false;
            comboSortField_ATK.SelectedIndex = 0; // сортировать по первому пункту
            comboSortOrder_ATK.SelectedIndex = 0; // по возрастанию
            ApplyFiltersAndRefresh_ATK(); // перерисовать
        }

        // Считаю статистику и показываю её в блоке "Статистика"
        private void UpdateStats_ATK(IReadOnlyCollection<Order_ATK>? list = null)
        {
            var src = list ?? (bindingOrders_ATK.List.Cast<Order_ATK>().ToList()); // беру текущие элементы грида
            var (count, sum, avg, min, max) = dataService_ATK.GetStats(src);        // считаю через сервис
            labelCount_ATK.Text = $"Количество: {count}";     // сколько строк
            labelSum_ATK.Text = $"Сумма: {sum:0.##}";          // сумма стоимостей
            labelAvg_ATK.Text = $"Среднее: {avg:0.##}";        // средняя стоимость
            labelMin_ATK.Text = $"Min: {min:0.##}";            // минимальная
            labelMax_ATK.Text = $"Max: {max:0.##}";            // максимальная
            statusLabel_ATK.Text = $"Показано: {count}";        // статус внизу
        }

        // Когда я кликаю строку в таблице – заполняю поля справа значениями из неё
        private void FillEditorFromSelection_ATK()
        {
            if (bindingOrders_ATK.Current is not Order_ATK o) return; // если ничего не выбрано – выхожу
            // Переношу значения в поля редактирования
            textBoxLastName_ATK.Text = o.CustomerLastName;
            textBoxFirstName_ATK.Text = o.CustomerFirstName;
            textBoxMiddleName_ATK.Text = o.CustomerMiddleName;
            textBoxAccount_ATK.Text = o.AccountNumber;
            textBoxAddress_ATK.Text = o.Address;
            textBoxPhone_ATK.Text = o.Phone;
            textBoxOrderNumber_ATK.Text = o.OrderNumber;
            dateExecution_ATK.Value = new DateTime(o.ExecutionDate.Year, o.ExecutionDate.Month, o.ExecutionDate.Day);
            textBoxProduct_ATK.Text = o.ProductName;
            numericQuantity_ATK.Value = o.Quantity;
            numericPrice_ATK.Value = o.UnitPrice;
        }

        // Создаю объект заказа из того, что сейчас введено в полях
        private Order_ATK BuildOrderFromEditor_ATK()
        {
            return new Order_ATK(
                textBoxLastName_ATK.Text.Trim(),      // фамилия
                textBoxFirstName_ATK.Text.Trim(),     // имя
                textBoxMiddleName_ATK.Text.Trim(),    // отчество
                textBoxAccount_ATK.Text.Trim(),       // счёт
                textBoxAddress_ATK.Text.Trim(),       // адрес
                textBoxPhone_ATK.Text.Trim(),         // телефон
                textBoxOrderNumber_ATK.Text.Trim(),   // номер заказа
                DateOnly.FromDateTime(dateExecution_ATK.Value.Date), // дата
                textBoxProduct_ATK.Text.Trim(),       // товар
                (int)numericQuantity_ATK.Value,       // количество
                numericPrice_ATK.Value                // цена за единицу
            );
        }

        // Добавляю заказ в общий список и обновляю таблицу
        private void AddOrder_ATK()
        {
            var o = BuildOrderFromEditor_ATK(); // читаю поля
            allOrders_ATK.Add(o);               // добавляю
            ApplyFiltersAndRefresh_ATK();       // обновляю отображение
        }

        // Изменяю выбранный заказ значениями из полей
        private void UpdateOrder_ATK()
        {
            if (bindingOrders_ATK.Current is not Order_ATK selected) return; // если ничего не выделено
            var idx = allOrders_ATK.FindIndex(x => ReferenceEquals(x, selected)); // нахожу индекс в списке
            if (idx < 0) return; // на всякий случай
            allOrders_ATK[idx] = BuildOrderFromEditor_ATK(); // заменяю
            ApplyFiltersAndRefresh_ATK(); // и обновляю грид
        }

        // Удаляю выделенный заказ
        private void DeleteOrder_ATK()
        {
            if (bindingOrders_ATK.Current is not Order_ATK selected) return; // если пусто – выхожу
            var idx = allOrders_ATK.FindIndex(x => ReferenceEquals(x, selected)); // ищу где он в списке
            if (idx < 0) return;
            allOrders_ATK.RemoveAt(idx); // удаляю
            ApplyFiltersAndRefresh_ATK(); // обновляю отображение
        }

        // Очищаю все поля ввода (на случай, если хочу быстро набрать новый заказ)
        private void ClearEditor_ATK()
        {
            textBoxLastName_ATK.Clear();
            textBoxFirstName_ATK.Clear();
            textBoxMiddleName_ATK.Clear();
            textBoxAccount_ATK.Clear();
            textBoxAddress_ATK.Clear();
            textBoxPhone_ATK.Clear();
            textBoxOrderNumber_ATK.Clear();
            textBoxProduct_ATK.Clear();
            numericQuantity_ATK.Value = 0;
            numericPrice_ATK.Value = 0;
            dateExecution_ATK.Value = DateTime.Today; // ставлю сегодняшнюю дату
        }

        // Здесь я рисую простую столбиковую диаграмму по суммам заказов по товарам
        private void panelChart_ATK_Paint(object? sender, PaintEventArgs e)
        {
            // Беру текущий список в таблице
            var items = bindingOrders_ATK.List.Cast<Order_ATK>();

            // Группирую по названию товара и считаю сумму стоимости
            var grouped = items.GroupBy(o => o.ProductName)
                               .Select(g => new { Product = g.Key, Sum = g.Sum(x => (double)x.OrderCost) })
                               .OrderByDescending(x => x.Sum)
                               .Take(10) // беру не больше 10, чтобы было читабельно
                               .ToList();

            var g2 = e.Graphics; // объект для рисования
            g2.Clear(SystemColors.Window); // очищаю фон
            if (grouped.Count == 0) return; // если данных нет – ничего не рисую

            // Немного математики для красивых столбиков
            int left = 40, bottom = panelChart_ATK.Height - 40, right = panelChart_ATK.Width - 20, top = 20;
            var width = right - left; var height = bottom - top;
            g2.DrawLine(Pens.Black, left, bottom, right, bottom); // ось X
            g2.DrawLine(Pens.Black, left, bottom, left, top);     // ось Y
            double max = grouped.Max(x => x.Sum); // максимальное значение по Y
            int n = grouped.Count;                 // сколько столбиков
            int barW = Math.Max(20, (int)(width / (n * 1.5))); // ширина каждого столбика
            int spacing = (width - barW * n) / Math.Max(1, n + 1); // расстояние между ними
            int x = left + spacing; // стартовая позиция по X
            using var brush = new SolidBrush(Color.SteelBlue); // цвет столбиков
            using var font = new Font(FontFamily.GenericSansSerif, 8); // маленький шрифт для подписей

            foreach (var it in grouped)
            {
                int barH = (int)(height * (it.Sum / max));         // высота столбика
                g2.FillRectangle(brush, x, bottom - barH, barW, barH); // сам столбик
                g2.DrawRectangle(Pens.Black, x, bottom - barH, barW, barH); // рамка
                g2.DrawString(it.Product, font, Brushes.Black, x, bottom + 2); // подпись товара снизу
                g2.DrawString(it.Sum.ToString("0.##"), font, Brushes.Black, x, bottom - barH - 14); // сумма над столбиком
                x += barW + spacing; // двигаюсь вправо
            }
        }

        // Открываю CSV-файл и загружаю заказы
        private void menuOpen_ATK_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "CSV files|*.csv|All files|*.*", // показывать только CSV по умолчанию
                Title = "Выберите файл заказов"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                currentCsvPath_ATK = ofd.FileName;                // запоминаю путь
                allOrders_ATK = dataService_ATK.LoadFromCsv(ofd.FileName); // читаю файл
                ApplyFiltersAndRefresh_ATK();                     // обновляю таблицу
                statusLabel_ATK.Text = $"Загружено: {allOrders_ATK.Count}"; // пишу в статус
            }
        }

        // Сохраняю текущий список заказов в CSV
        private void menuSave_ATK_Click(object? sender, EventArgs e)
        {
            // Если путь ещё не выбран – спрашиваю у пользователя
            if (string.IsNullOrEmpty(currentCsvPath_ATK))
            {
                using var sfd = new SaveFileDialog
                {
                    Filter = "CSV files|*.csv|All files|*.*", // по умолчанию CSV
                    Title = "Сохранить файл заказов",
                    FileName = "orders.csv" // предлагаю имя
                };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    currentCsvPath_ATK = sfd.FileName; // сохраняю выбранный путь
                }
                else return; // если отмена – выхожу
            }
            dataService_ATK.SaveToCsv(currentCsvPath_ATK!, allOrders_ATK); // записываю файл
            statusLabel_ATK.Text = $"Сохранено: {allOrders_ATK.Count}"; // сообщаю в статусе
        }

        // Простой выход из приложения
        private void menuExit_ATK_Click(object? sender, EventArgs e) => Close();

        // Окошко "О программе" – краткая информация
        private void menuAbout_ATK_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Менеджер заказов. Ввод, редактирование, поиск, сортировка, фильтрация, статистика и диаграмма. CSV + UnitTests.\nАвтор: студент-первокурсник (АТК)",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
