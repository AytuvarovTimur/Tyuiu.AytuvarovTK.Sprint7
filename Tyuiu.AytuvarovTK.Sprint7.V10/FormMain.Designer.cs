namespace Tyuiu.AytuvarovTK.Sprint7.V10
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStripMain_ATK;
        private ToolStripMenuItem menuFile_ATK;
        private ToolStripMenuItem menuOpen_ATK;
        private ToolStripMenuItem menuSave_ATK;
        private ToolStripMenuItem menuExit_ATK;
        private ToolStripMenuItem menuHelp_ATK;
        private ToolStripMenuItem menuAbout_ATK;
        private ToolStrip toolStripMain_ATK;
        private ToolStripButton toolButtonOpen_ATK;
        private ToolStripButton toolButtonSave_ATK;
        private StatusStrip statusStripMain_ATK;
        private ToolStripStatusLabel statusLabel_ATK;
        private Panel panelTop_ATK;
        private TextBox textBoxSearch_ATK;
        private Button buttonSearch_ATK;
        private DateTimePicker dateFrom_ATK;
        private DateTimePicker dateTo_ATK;
        private CheckBox checkFrom_ATK;
        private CheckBox checkTo_ATK;
        private ComboBox comboSortField_ATK;
        private ComboBox comboSortOrder_ATK;
        private Button buttonApplyFilter_ATK;
        private Button buttonClearFilter_ATK;
        private GroupBox groupStats_ATK;
        private Label labelCount_ATK;
        private Label labelSum_ATK;
        private Label labelAvg_ATK;
        private Label labelMin_ATK;
        private Label labelMax_ATK;
        private TabControl tabMain_ATK;
        private TabPage tabPageOrders_ATK;
        private TabPage tabPageChart_ATK;
        private DataGridView dataGridOrders_ATK;
        private GroupBox groupAdd_ATK;
        private TableLayoutPanel tableAdd_ATK;
        private TextBox textBoxLastName_ATK;
        private TextBox textBoxFirstName_ATK;
        private TextBox textBoxMiddleName_ATK;
        private TextBox textBoxAccount_ATK;
        private TextBox textBoxAddress_ATK;
        private TextBox textBoxPhone_ATK;
        private TextBox textBoxOrderNumber_ATK;
        private DateTimePicker dateExecution_ATK;
        private TextBox textBoxProduct_ATK;
        private NumericUpDown numericQuantity_ATK;
        private NumericUpDown numericPrice_ATK;
        private Button buttonAdd_ATK;
        private Button buttonUpdate_ATK;
        private Button buttonDelete_ATK;
        private Button buttonClearInputs_ATK;
        private Panel panelChart_ATK;
        private Button buttonUpdateChart_ATK;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStripMain_ATK = new MenuStrip();
            menuFile_ATK = new ToolStripMenuItem();
            menuOpen_ATK = new ToolStripMenuItem();
            menuSave_ATK = new ToolStripMenuItem();
            menuExit_ATK = new ToolStripMenuItem();
            menuHelp_ATK = new ToolStripMenuItem();
            menuAbout_ATK = new ToolStripMenuItem();
            toolStripMain_ATK = new ToolStrip();
            toolButtonOpen_ATK = new ToolStripButton();
            toolButtonSave_ATK = new ToolStripButton();
            statusStripMain_ATK = new StatusStrip();
            statusLabel_ATK = new ToolStripStatusLabel();
            panelTop_ATK = new Panel();
            dateTo_ATK = new DateTimePicker();
            dateFrom_ATK = new DateTimePicker();
            textBoxSearch_ATK = new TextBox();
            buttonSearch_ATK = new Button();
            checkFrom_ATK = new CheckBox();
            checkTo_ATK = new CheckBox();
            comboSortField_ATK = new ComboBox();
            comboSortOrder_ATK = new ComboBox();
            buttonApplyFilter_ATK = new Button();
            buttonClearFilter_ATK = new Button();
            groupStats_ATK = new GroupBox();
            labelCount_ATK = new Label();
            labelSum_ATK = new Label();
            labelAvg_ATK = new Label();
            labelMin_ATK = new Label();
            labelMax_ATK = new Label();
            buttonUpdateChart_ATK = new Button();
            tabMain_ATK = new TabControl();
            tabPageOrders_ATK = new TabPage();
            dataGridOrders_ATK = new DataGridView();
            groupAdd_ATK = new GroupBox();
            tableAdd_ATK = new TableLayoutPanel();
            textBoxFirstName_ATK = new TextBox();
            textBoxMiddleName_ATK = new TextBox();
            textBoxAccount_ATK = new TextBox();
            textBoxAddress_ATK = new TextBox();
            textBoxPhone_ATK = new TextBox();
            textBoxOrderNumber_ATK = new TextBox();
            textBoxProduct_ATK = new TextBox();
            numericQuantity_ATK = new NumericUpDown();
            numericPrice_ATK = new NumericUpDown();
            panelButtons = new FlowLayoutPanel();
            buttonAdd_ATK = new Button();
            buttonUpdate_ATK = new Button();
            buttonDelete_ATK = new Button();
            buttonClearInputs_ATK = new Button();
            textBoxLastName_ATK = new TextBox();
            dateExecution_ATK = new DateTimePicker();
            tabPageChart_ATK = new TabPage();
            panelChart_ATK = new Panel();
            menuStripMain_ATK.SuspendLayout();
            toolStripMain_ATK.SuspendLayout();
            statusStripMain_ATK.SuspendLayout();
            panelTop_ATK.SuspendLayout();
            groupStats_ATK.SuspendLayout();
            tabMain_ATK.SuspendLayout();
            tabPageOrders_ATK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridOrders_ATK).BeginInit();
            groupAdd_ATK.SuspendLayout();
            tableAdd_ATK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericQuantity_ATK).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericPrice_ATK).BeginInit();
            panelButtons.SuspendLayout();
            tabPageChart_ATK.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripMain_ATK
            // 
            menuStripMain_ATK.Items.AddRange(new ToolStripItem[] { menuFile_ATK, menuHelp_ATK });
            menuStripMain_ATK.Location = new Point(0, 0);
            menuStripMain_ATK.Name = "menuStripMain_ATK";
            menuStripMain_ATK.Size = new Size(1200, 24);
            menuStripMain_ATK.TabIndex = 0;
            // 
            // menuFile_ATK
            // 
            menuFile_ATK.DropDownItems.AddRange(new ToolStripItem[] { menuOpen_ATK, menuSave_ATK, menuExit_ATK });
            menuFile_ATK.Name = "menuFile_ATK";
            menuFile_ATK.Size = new Size(48, 20);
            menuFile_ATK.Text = "Файл";
            // 
            // menuOpen_ATK
            // 
            menuOpen_ATK.Name = "menuOpen_ATK";
            menuOpen_ATK.Size = new Size(157, 22);
            menuOpen_ATK.Text = "Открыть CSV";
            // 
            // menuSave_ATK
            // 
            menuSave_ATK.Name = "menuSave_ATK";
            menuSave_ATK.Size = new Size(157, 22);
            menuSave_ATK.Text = "Сохранить CSV";
            // 
            // menuExit_ATK
            // 
            menuExit_ATK.Name = "menuExit_ATK";
            menuExit_ATK.Size = new Size(157, 22);
            menuExit_ATK.Text = "Выход";
            // 
            // menuHelp_ATK
            // 
            menuHelp_ATK.DropDownItems.AddRange(new ToolStripItem[] { menuAbout_ATK });
            menuHelp_ATK.Name = "menuHelp_ATK";
            menuHelp_ATK.Size = new Size(65, 20);
            menuHelp_ATK.Text = "Справка";
            // 
            // menuAbout_ATK
            // 
            menuAbout_ATK.Name = "menuAbout_ATK";
            menuAbout_ATK.Size = new Size(149, 22);
            menuAbout_ATK.Text = "О программе";
            // 
            // toolStripMain_ATK
            // 
            toolStripMain_ATK.Items.AddRange(new ToolStripItem[] { toolButtonOpen_ATK, toolButtonSave_ATK });
            toolStripMain_ATK.Location = new Point(0, 24);
            toolStripMain_ATK.Name = "toolStripMain_ATK";
            toolStripMain_ATK.Size = new Size(1200, 25);
            toolStripMain_ATK.TabIndex = 1;
            // 
            // toolButtonOpen_ATK
            // 
            toolButtonOpen_ATK.Name = "toolButtonOpen_ATK";
            toolButtonOpen_ATK.Size = new Size(58, 22);
            toolButtonOpen_ATK.Text = "Открыть";
            // 
            // toolButtonSave_ATK
            // 
            toolButtonSave_ATK.Name = "toolButtonSave_ATK";
            toolButtonSave_ATK.Size = new Size(70, 22);
            toolButtonSave_ATK.Text = "Сохранить";
            // 
            // statusStripMain_ATK
            // 
            statusStripMain_ATK.Items.AddRange(new ToolStripItem[] { statusLabel_ATK });
            statusStripMain_ATK.Location = new Point(0, 678);
            statusStripMain_ATK.Name = "statusStripMain_ATK";
            statusStripMain_ATK.Size = new Size(1200, 22);
            statusStripMain_ATK.TabIndex = 3;
            // 
            // statusLabel_ATK
            // 
            statusLabel_ATK.Name = "statusLabel_ATK";
            statusLabel_ATK.Size = new Size(38, 17);
            statusLabel_ATK.Text = "Готов";
            // 
            // panelTop_ATK
            // 
            panelTop_ATK.Controls.Add(dateTo_ATK);
            panelTop_ATK.Controls.Add(dateFrom_ATK);
            panelTop_ATK.Controls.Add(textBoxSearch_ATK);
            panelTop_ATK.Controls.Add(buttonSearch_ATK);
            panelTop_ATK.Controls.Add(checkFrom_ATK);
            panelTop_ATK.Controls.Add(checkTo_ATK);
            panelTop_ATK.Controls.Add(comboSortField_ATK);
            panelTop_ATK.Controls.Add(comboSortOrder_ATK);
            panelTop_ATK.Controls.Add(buttonApplyFilter_ATK);
            panelTop_ATK.Controls.Add(buttonClearFilter_ATK);
            panelTop_ATK.Controls.Add(groupStats_ATK);
            panelTop_ATK.Controls.Add(buttonUpdateChart_ATK);
            panelTop_ATK.Dock = DockStyle.Top;
            panelTop_ATK.Location = new Point(0, 49);
            panelTop_ATK.Name = "panelTop_ATK";
            panelTop_ATK.Padding = new Padding(8);
            panelTop_ATK.Size = new Size(1200, 120);
            panelTop_ATK.TabIndex = 1;
            // 
            // dateTo_ATK
            // 
            dateTo_ATK.Format = DateTimePickerFormat.Short;
            dateTo_ATK.Location = new Point(186, 44);
            dateTo_ATK.Name = "dateTo_ATK";
            dateTo_ATK.Size = new Size(109, 23);
            dateTo_ATK.TabIndex = 5;
            // 
            // dateFrom_ATK
            // 
            dateFrom_ATK.Format = DateTimePickerFormat.Short;
            dateFrom_ATK.Location = new Point(35, 44);
            dateFrom_ATK.Name = "dateFrom_ATK";
            dateFrom_ATK.Size = new Size(109, 23);
            dateFrom_ATK.TabIndex = 3;
            // 
            // textBoxSearch_ATK
            // 
            textBoxSearch_ATK.Location = new Point(12, 12);
            textBoxSearch_ATK.Name = "textBoxSearch_ATK";
            textBoxSearch_ATK.PlaceholderText = "Поиск клиента (ФИО)";
            textBoxSearch_ATK.Size = new Size(200, 23);
            textBoxSearch_ATK.TabIndex = 0;
            // 
            // buttonSearch_ATK
            // 
            buttonSearch_ATK.Location = new Point(220, 10);
            buttonSearch_ATK.Name = "buttonSearch_ATK";
            buttonSearch_ATK.Size = new Size(75, 23);
            buttonSearch_ATK.TabIndex = 1;
            buttonSearch_ATK.Text = "Найти";
            // 
            // checkFrom_ATK
            // 
            checkFrom_ATK.Location = new Point(4, 44);
            checkFrom_ATK.Name = "checkFrom_ATK";
            checkFrom_ATK.Size = new Size(104, 24);
            checkFrom_ATK.TabIndex = 2;
            checkFrom_ATK.Text = "с";
            // 
            // checkTo_ATK
            // 
            checkTo_ATK.Location = new Point(150, 44);
            checkTo_ATK.Name = "checkTo_ATK";
            checkTo_ATK.Size = new Size(104, 24);
            checkTo_ATK.TabIndex = 4;
            checkTo_ATK.Text = "по";
            // 
            // comboSortField_ATK
            // 
            comboSortField_ATK.DropDownStyle = ComboBoxStyle.DropDownList;
            comboSortField_ATK.Items.AddRange(new object[] { "Дата исполнения", "Цена", "Количество", "Стоимость", "Фамилия", "Номер заказа" });
            comboSortField_ATK.Location = new Point(300, 12);
            comboSortField_ATK.Name = "comboSortField_ATK";
            comboSortField_ATK.Size = new Size(160, 23);
            comboSortField_ATK.TabIndex = 6;
            // 
            // comboSortOrder_ATK
            // 
            comboSortOrder_ATK.DropDownStyle = ComboBoxStyle.DropDownList;
            comboSortOrder_ATK.Items.AddRange(new object[] { "По возрастанию", "По убыванию" });
            comboSortOrder_ATK.Location = new Point(470, 12);
            comboSortOrder_ATK.Name = "comboSortOrder_ATK";
            comboSortOrder_ATK.Size = new Size(120, 23);
            comboSortOrder_ATK.TabIndex = 7;
            // 
            // buttonApplyFilter_ATK
            // 
            buttonApplyFilter_ATK.Location = new Point(610, 10);
            buttonApplyFilter_ATK.Name = "buttonApplyFilter_ATK";
            buttonApplyFilter_ATK.Size = new Size(84, 23);
            buttonApplyFilter_ATK.TabIndex = 8;
            buttonApplyFilter_ATK.Text = "Применить";
            // 
            // buttonClearFilter_ATK
            // 
            buttonClearFilter_ATK.Location = new Point(700, 10);
            buttonClearFilter_ATK.Name = "buttonClearFilter_ATK";
            buttonClearFilter_ATK.Size = new Size(75, 23);
            buttonClearFilter_ATK.TabIndex = 9;
            buttonClearFilter_ATK.Text = "Сбросить";
            // 
            // groupStats_ATK
            // 
            groupStats_ATK.Controls.Add(labelCount_ATK);
            groupStats_ATK.Controls.Add(labelSum_ATK);
            groupStats_ATK.Controls.Add(labelAvg_ATK);
            groupStats_ATK.Controls.Add(labelMin_ATK);
            groupStats_ATK.Controls.Add(labelMax_ATK);
            groupStats_ATK.Location = new Point(300, 40);
            groupStats_ATK.Name = "groupStats_ATK";
            groupStats_ATK.Size = new Size(520, 70);
            groupStats_ATK.TabIndex = 10;
            groupStats_ATK.TabStop = false;
            groupStats_ATK.Text = "Статистика";
            // 
            // labelCount_ATK
            // 
            labelCount_ATK.Location = new Point(10, 20);
            labelCount_ATK.Name = "labelCount_ATK";
            labelCount_ATK.Size = new Size(100, 23);
            labelCount_ATK.TabIndex = 0;
            // 
            // labelSum_ATK
            // 
            labelSum_ATK.Location = new Point(10, 40);
            labelSum_ATK.Name = "labelSum_ATK";
            labelSum_ATK.Size = new Size(100, 23);
            labelSum_ATK.TabIndex = 1;
            // 
            // labelAvg_ATK
            // 
            labelAvg_ATK.Location = new Point(140, 20);
            labelAvg_ATK.Name = "labelAvg_ATK";
            labelAvg_ATK.Size = new Size(100, 23);
            labelAvg_ATK.TabIndex = 2;
            // 
            // labelMin_ATK
            // 
            labelMin_ATK.Location = new Point(140, 40);
            labelMin_ATK.Name = "labelMin_ATK";
            labelMin_ATK.Size = new Size(100, 23);
            labelMin_ATK.TabIndex = 3;
            // 
            // labelMax_ATK
            // 
            labelMax_ATK.Location = new Point(270, 20);
            labelMax_ATK.Name = "labelMax_ATK";
            labelMax_ATK.Size = new Size(100, 23);
            labelMax_ATK.TabIndex = 4;
            // 
            // buttonUpdateChart_ATK
            // 
            buttonUpdateChart_ATK.Location = new Point(830, 10);
            buttonUpdateChart_ATK.Name = "buttonUpdateChart_ATK";
            buttonUpdateChart_ATK.Size = new Size(75, 23);
            buttonUpdateChart_ATK.TabIndex = 11;
            buttonUpdateChart_ATK.Text = "Обновить диаграмму";
            // 
            // tabMain_ATK
            // 
            tabMain_ATK.Controls.Add(tabPageOrders_ATK);
            tabMain_ATK.Controls.Add(tabPageChart_ATK);
            tabMain_ATK.Dock = DockStyle.Fill;
            tabMain_ATK.Location = new Point(0, 169);
            tabMain_ATK.Name = "tabMain_ATK";
            tabMain_ATK.SelectedIndex = 0;
            tabMain_ATK.Size = new Size(1200, 509);
            tabMain_ATK.TabIndex = 0;
            // 
            // tabPageOrders_ATK
            // 
            tabPageOrders_ATK.Controls.Add(dataGridOrders_ATK);
            tabPageOrders_ATK.Controls.Add(groupAdd_ATK);
            tabPageOrders_ATK.Location = new Point(4, 24);
            tabPageOrders_ATK.Name = "tabPageOrders_ATK";
            tabPageOrders_ATK.Size = new Size(1192, 481);
            tabPageOrders_ATK.TabIndex = 0;
            tabPageOrders_ATK.Text = "Заказы";
            // 
            // dataGridOrders_ATK
            // 
            dataGridOrders_ATK.Dock = DockStyle.Fill;
            dataGridOrders_ATK.Location = new Point(0, 120);
            dataGridOrders_ATK.MultiSelect = false;
            dataGridOrders_ATK.Name = "dataGridOrders_ATK";
            dataGridOrders_ATK.ReadOnly = true;
            dataGridOrders_ATK.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridOrders_ATK.Size = new Size(1192, 361);
            dataGridOrders_ATK.TabIndex = 0;
            // 
            // groupAdd_ATK
            // 
            groupAdd_ATK.Controls.Add(tableAdd_ATK);
            groupAdd_ATK.Dock = DockStyle.Top;
            groupAdd_ATK.Location = new Point(0, 0);
            groupAdd_ATK.Name = "groupAdd_ATK";
            groupAdd_ATK.Size = new Size(1192, 120);
            groupAdd_ATK.TabIndex = 1;
            groupAdd_ATK.TabStop = false;
            groupAdd_ATK.Text = "Добавление записи";
            // 
            // tableAdd_ATK
            // 
            tableAdd_ATK.ColumnCount = 8;
            tableAdd_ATK.ColumnStyles.Add(new ColumnStyle());
            tableAdd_ATK.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableAdd_ATK.ColumnStyles.Add(new ColumnStyle());
            tableAdd_ATK.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableAdd_ATK.ColumnStyles.Add(new ColumnStyle());
            tableAdd_ATK.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableAdd_ATK.ColumnStyles.Add(new ColumnStyle());
            tableAdd_ATK.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableAdd_ATK.Controls.Add(textBoxFirstName_ATK, 3, 0);
            tableAdd_ATK.Controls.Add(textBoxMiddleName_ATK, 5, 0);
            tableAdd_ATK.Controls.Add(textBoxAccount_ATK, 7, 0);
            tableAdd_ATK.Controls.Add(textBoxAddress_ATK, 1, 1);
            tableAdd_ATK.Controls.Add(textBoxPhone_ATK, 3, 1);
            tableAdd_ATK.Controls.Add(textBoxOrderNumber_ATK, 5, 1);
            tableAdd_ATK.Controls.Add(textBoxProduct_ATK, 1, 2);
            tableAdd_ATK.Controls.Add(numericPrice_ATK, 5, 2);
            tableAdd_ATK.Controls.Add(panelButtons, 6, 2);
            tableAdd_ATK.Controls.Add(textBoxLastName_ATK, 1, 0);
            tableAdd_ATK.Controls.Add(dateExecution_ATK, 7, 1);
            tableAdd_ATK.Controls.Add(numericQuantity_ATK, 3, 2);
            tableAdd_ATK.Dock = DockStyle.Fill;
            tableAdd_ATK.Location = new Point(3, 19);
            tableAdd_ATK.Name = "tableAdd_ATK";
            tableAdd_ATK.RowCount = 3;
            tableAdd_ATK.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableAdd_ATK.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableAdd_ATK.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableAdd_ATK.Size = new Size(1186, 98);
            tableAdd_ATK.TabIndex = 0;
            // 
            // textBoxFirstName_ATK
            // 
            textBoxFirstName_ATK.Location = new Point(296, 3);
            textBoxFirstName_ATK.Name = "textBoxFirstName_ATK";
            textBoxFirstName_ATK.PlaceholderText = "Имя";
            textBoxFirstName_ATK.Size = new Size(100, 23);
            textBoxFirstName_ATK.TabIndex = 3;
            // 
            // textBoxMiddleName_ATK
            // 
            textBoxMiddleName_ATK.Location = new Point(589, 3);
            textBoxMiddleName_ATK.Name = "textBoxMiddleName_ATK";
            textBoxMiddleName_ATK.PlaceholderText = "Отчество";
            textBoxMiddleName_ATK.Size = new Size(100, 23);
            textBoxMiddleName_ATK.TabIndex = 5;
            // 
            // textBoxAccount_ATK
            // 
            textBoxAccount_ATK.Location = new Point(896, 3);
            textBoxAccount_ATK.Name = "textBoxAccount_ATK";
            textBoxAccount_ATK.PlaceholderText = "Номер счета";
            textBoxAccount_ATK.Size = new Size(100, 23);
            textBoxAccount_ATK.TabIndex = 7;
            // 
            // textBoxAddress_ATK
            // 
            textBoxAddress_ATK.Location = new Point(3, 33);
            textBoxAddress_ATK.Name = "textBoxAddress_ATK";
            textBoxAddress_ATK.PlaceholderText = "Адрес";
            textBoxAddress_ATK.Size = new Size(100, 23);
            textBoxAddress_ATK.TabIndex = 9;
            // 
            // textBoxPhone_ATK
            // 
            textBoxPhone_ATK.Location = new Point(296, 33);
            textBoxPhone_ATK.Name = "textBoxPhone_ATK";
            textBoxPhone_ATK.PlaceholderText = "Телефон";
            textBoxPhone_ATK.Size = new Size(100, 23);
            textBoxPhone_ATK.TabIndex = 11;
            // 
            // textBoxOrderNumber_ATK
            // 
            textBoxOrderNumber_ATK.Location = new Point(589, 33);
            textBoxOrderNumber_ATK.Name = "textBoxOrderNumber_ATK";
            textBoxOrderNumber_ATK.PlaceholderText = "Номер заказа";
            textBoxOrderNumber_ATK.Size = new Size(100, 23);
            textBoxOrderNumber_ATK.TabIndex = 13;
            // 
            // textBoxProduct_ATK
            // 
            textBoxProduct_ATK.Location = new Point(3, 63);
            textBoxProduct_ATK.Name = "textBoxProduct_ATK";
            textBoxProduct_ATK.PlaceholderText = "Товар";
            textBoxProduct_ATK.Size = new Size(100, 23);
            textBoxProduct_ATK.TabIndex = 17;
            // 
            // numericQuantity_ATK
            // 
            numericQuantity_ATK.Location = new Point(296, 63);
            numericQuantity_ATK.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numericQuantity_ATK.Name = "numericQuantity_ATK";
            numericQuantity_ATK.Size = new Size(120, 23);
            numericQuantity_ATK.TabIndex = 19;
            numericQuantity_ATK.ThousandsSeparator = true;
            // 
            // numericPrice_ATK
            // 
            numericPrice_ATK.DecimalPlaces = 2;
            numericPrice_ATK.Location = new Point(589, 63);
            numericPrice_ATK.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numericPrice_ATK.Name = "numericPrice_ATK";
            numericPrice_ATK.Size = new Size(120, 23);
            numericPrice_ATK.TabIndex = 21;
            numericPrice_ATK.ThousandsSeparator = true;
            // 
            // panelButtons
            // 
            tableAdd_ATK.SetColumnSpan(panelButtons, 2);
            panelButtons.Controls.Add(buttonAdd_ATK);
            panelButtons.Controls.Add(buttonUpdate_ATK);
            panelButtons.Controls.Add(buttonDelete_ATK);
            panelButtons.Controls.Add(buttonClearInputs_ATK);
            panelButtons.Location = new Point(882, 63);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(200, 32);
            panelButtons.TabIndex = 22;
            // 
            // buttonAdd_ATK
            // 
            buttonAdd_ATK.Location = new Point(3, 3);
            buttonAdd_ATK.Name = "buttonAdd_ATK";
            buttonAdd_ATK.Size = new Size(75, 23);
            buttonAdd_ATK.TabIndex = 0;
            buttonAdd_ATK.Text = "Добавить";
            // 
            // buttonUpdate_ATK
            // 
            buttonUpdate_ATK.Location = new Point(84, 3);
            buttonUpdate_ATK.Name = "buttonUpdate_ATK";
            buttonUpdate_ATK.Size = new Size(75, 23);
            buttonUpdate_ATK.TabIndex = 1;
            buttonUpdate_ATK.Text = "Изменить";
            // 
            // buttonDelete_ATK
            // 
            buttonDelete_ATK.Location = new Point(3, 32);
            buttonDelete_ATK.Name = "buttonDelete_ATK";
            buttonDelete_ATK.Size = new Size(75, 23);
            buttonDelete_ATK.TabIndex = 2;
            buttonDelete_ATK.Text = "Удалить";
            // 
            // buttonClearInputs_ATK
            // 
            buttonClearInputs_ATK.Location = new Point(84, 32);
            buttonClearInputs_ATK.Name = "buttonClearInputs_ATK";
            buttonClearInputs_ATK.Size = new Size(75, 23);
            buttonClearInputs_ATK.TabIndex = 3;
            buttonClearInputs_ATK.Text = "Очистить";
            // 
            // textBoxLastName_ATK
            // 
            textBoxLastName_ATK.Location = new Point(3, 3);
            textBoxLastName_ATK.Name = "textBoxLastName_ATK";
            textBoxLastName_ATK.PlaceholderText = "Фамилия";
            textBoxLastName_ATK.Size = new Size(100, 23);
            textBoxLastName_ATK.TabIndex = 1;
            // 
            // dateExecution_ATK
            // 
            dateExecution_ATK.Format = DateTimePickerFormat.Short;
            dateExecution_ATK.Location = new Point(896, 33);
            dateExecution_ATK.Name = "dateExecution_ATK";
            dateExecution_ATK.Size = new Size(186, 23);
            dateExecution_ATK.TabIndex = 15;
            // 
            // tabPageChart_ATK
            // 
            tabPageChart_ATK.Controls.Add(panelChart_ATK);
            tabPageChart_ATK.Location = new Point(4, 24);
            tabPageChart_ATK.Name = "tabPageChart_ATK";
            tabPageChart_ATK.Size = new Size(1192, 481);
            tabPageChart_ATK.TabIndex = 1;
            tabPageChart_ATK.Text = "Диаграмма";
            // 
            // panelChart_ATK
            // 
            panelChart_ATK.BackColor = SystemColors.Window;
            panelChart_ATK.Dock = DockStyle.Fill;
            panelChart_ATK.Location = new Point(0, 0);
            panelChart_ATK.Name = "panelChart_ATK";
            panelChart_ATK.Size = new Size(1192, 481);
            panelChart_ATK.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 700);
            Controls.Add(tabMain_ATK);
            Controls.Add(panelTop_ATK);
            Controls.Add(statusStripMain_ATK);
            Controls.Add(toolStripMain_ATK);
            Controls.Add(menuStripMain_ATK);
            MainMenuStrip = menuStripMain_ATK;
            Name = "FormMain";
            Text = "Менеджер заказов_ATK";
            menuStripMain_ATK.ResumeLayout(false);
            menuStripMain_ATK.PerformLayout();
            toolStripMain_ATK.ResumeLayout(false);
            toolStripMain_ATK.PerformLayout();
            statusStripMain_ATK.ResumeLayout(false);
            statusStripMain_ATK.PerformLayout();
            panelTop_ATK.ResumeLayout(false);
            panelTop_ATK.PerformLayout();
            groupStats_ATK.ResumeLayout(false);
            tabMain_ATK.ResumeLayout(false);
            tabPageOrders_ATK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridOrders_ATK).EndInit();
            groupAdd_ATK.ResumeLayout(false);
            tableAdd_ATK.ResumeLayout(false);
            tableAdd_ATK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericQuantity_ATK).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericPrice_ATK).EndInit();
            panelButtons.ResumeLayout(false);
            tabPageChart_ATK.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private FlowLayoutPanel panelButtons;
    }
}
