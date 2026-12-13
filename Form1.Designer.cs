using System.Drawing;
using System.Windows.Forms;

namespace Lab2
{
    // В этом файле описаны элементы интерфейса и их расположение на форме.
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private TabControl tabControl = null!;
        private TabPage tabRifles = null!;
        private TabPage tabPistols = null!;

        private DataGridView dgvRifles = null!;
        private DataGridView dgvPistols = null!;
        private FlowLayoutPanel panelRifles = null!;
        private FlowLayoutPanel panelPistols = null!;

        private TextBox txtRifleName = null!;
        private TextBox txtRifleCaliber = null!;
        private NumericUpDown nudRifleCapacity = null!;
        private NumericUpDown nudRifleRange = null!;
        private NumericUpDown nudRifleSlots = null!;
        private ComboBox cmbRifleMode = null!;
        private ComboBox cmbRifleMagazine = null!;

        private TextBox txtPistolName = null!;
        private TextBox txtPistolCaliber = null!;
        private NumericUpDown nudPistolCapacity = null!;
        private TextBox txtPistolCartridge = null!;
        private NumericUpDown nudPistolShotDuration = null!;
        private NumericUpDown nudPistolReloadDuration = null!;
        private ComboBox cmbPistolGrip = null!;

        private Button btnRifleAdd = null!;
        private Button btnRifleUpdate = null!;
        private Button btnRifleDelete = null!;
        private Button btnRifleClear = null!;
        private Button btnRifleShootSingle = null!;
        private Button btnRifleShootBurst = null!;
        private Button btnRifleReload = null!;
        private Button btnRifleReloadExtended = null!;
        private Button btnRifleToggleBayonet = null!;
        private Button btnRifleToggleStock = null!;

        private Button btnPistolAdd = null!;
        private Button btnPistolUpdate = null!;
        private Button btnPistolDelete = null!;
        private Button btnPistolClear = null!;
        private Button btnPistolShootSingle = null!;
        private Button btnPistolShootBurst = null!;
        private Button btnPistolReload = null!;
        private Button btnPistolReloadExtended = null!;
        private Button btnPistolGrip = null!;
        private Button btnPistolTrajectory = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControl = new TabControl();
            tabRifles = new TabPage();
            tabPistols = new TabPage();

            dgvRifles = CreateGrid();
            dgvPistols = CreateGrid();
            panelRifles = new FlowLayoutPanel();
            panelPistols = new FlowLayoutPanel();

            txtRifleName = new TextBox();
            txtRifleCaliber = new TextBox();
            nudRifleCapacity = CreateNumber(1, 500, 30);
            nudRifleRange = CreateNumber(0, 5000, 400);
            nudRifleSlots = CreateNumber(0, 20, 4);
            cmbRifleMode = CreateCombo("Одиночный", "Очередь");
            cmbRifleMagazine = CreateCombo("Обычный", "Увеличенный");

            txtPistolName = new TextBox();
            txtPistolCaliber = new TextBox();
            nudPistolCapacity = CreateNumber(1, 100, 15);
            txtPistolCartridge = new TextBox();
            nudPistolShotDuration = CreateDecimalNumber(0.1m, 30m, 0.5m);
            nudPistolReloadDuration = CreateDecimalNumber(0.1m, 60m, 1.5m);
            cmbPistolGrip = CreateCombo("Одной рукой", "Двумя руками");

            btnRifleAdd = CreateButton("Добавить");
            btnRifleUpdate = CreateButton("Изменить");
            btnRifleDelete = CreateButton("Удалить");
            btnRifleClear = CreateButton("Очистить поля");
            btnRifleShootSingle = CreateButton("Выстрелить одиночно");
            btnRifleShootBurst = CreateButton("Выстрелить очередью");
            btnRifleReload = CreateButton("Обычный магазин");
            btnRifleReloadExtended = CreateButton("Увеличенный магазин");
            btnRifleToggleBayonet = CreateButton("Изменить состояние штык-ножа");
            btnRifleToggleBayonet.Width = 245;
            btnRifleToggleStock = CreateButton("Изменить состояние приклада");
            btnRifleToggleStock.Width = 245;

            btnPistolAdd = CreateButton("Добавить");
            btnPistolUpdate = CreateButton("Изменить");
            btnPistolDelete = CreateButton("Удалить");
            btnPistolClear = CreateButton("Очистить поля");
            btnPistolShootSingle = CreateButton("Выстрелить одиночно");
            btnPistolShootBurst = CreateButton("Выстрелить очередью");
            btnPistolReload = CreateButton("Обычный магазин");
            btnPistolReloadExtended = CreateButton("Увеличенный магазин");
            btnPistolGrip = CreateButton("Сменить позицию хвата");
            btnPistolTrajectory = CreateButton("Рассчитать траекторию полёта пули");
            btnPistolTrajectory.Width = 250;

            SuspendLayout();

            Text = "Лабораторная работа № 2 — Огнестрельное оружие";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1100, 760);
            ClientSize = new Size(1280, 820);
            Font = new Font("Segoe UI", 9F);

            tabControl.Dock = DockStyle.Fill;
            tabControl.Controls.Add(tabRifles);
            tabControl.Controls.Add(tabPistols);

            tabRifles.Text = "Штурмовые винтовки";
            tabPistols.Text = "Пистолеты";

            BuildTabLayout(tabRifles, dgvRifles, panelRifles);
            BuildTabLayout(tabPistols, dgvPistols, panelPistols);

            // Поля и кнопки управления винтовками.
            AddField(panelRifles, "Название", txtRifleName);
            AddField(panelRifles, "Калибр", txtRifleCaliber);
            AddField(panelRifles, "Вместимость магазина", nudRifleCapacity);
            AddField(panelRifles, "Дальность поражения", nudRifleRange);
            AddField(panelRifles, "Количество обвесов", nudRifleSlots);
            AddField(panelRifles, "Режим стрельбы", cmbRifleMode);
            AddField(panelRifles, "Тип магазина", cmbRifleMagazine);
            AddSection(panelRifles, "Управление записями");
            AddControls(panelRifles, btnRifleAdd, btnRifleUpdate, btnRifleDelete, btnRifleClear);
            AddSection(panelRifles, "Методы класса «Штурмовая винтовка»");
            AddControls(panelRifles, btnRifleShootSingle, btnRifleShootBurst,
                btnRifleReload, btnRifleReloadExtended, btnRifleToggleBayonet,
                btnRifleToggleStock);

            // Поля и кнопки управления пистолетами.
            AddField(panelPistols, "Название", txtPistolName);
            AddField(panelPistols, "Калибр", txtPistolCaliber);
            AddField(panelPistols, "Вместимость магазина", nudPistolCapacity);
            AddField(panelPistols, "Тип патрона", txtPistolCartridge);
            AddField(panelPistols, "Длительность выстрела, с", nudPistolShotDuration);
            AddField(panelPistols, "Длительность перезарядки, с", nudPistolReloadDuration);
            AddField(panelPistols, "Позиция хвата", cmbPistolGrip);
            AddSection(panelPistols, "Управление записями");
            AddControls(panelPistols, btnPistolAdd, btnPistolUpdate, btnPistolDelete, btnPistolClear);
            AddSection(panelPistols, "Методы класса «Пистолет»");
            AddControls(panelPistols, btnPistolShootSingle,
                btnPistolShootBurst, btnPistolReload, btnPistolReloadExtended, btnPistolGrip);
            AddSection(panelPistols, "Учебный расчёт траектории");
            AddControls(panelPistols, btnPistolTrajectory);

            Controls.Add(tabControl);
            ResumeLayout(false);
        }

        // Общая настройка вкладки: таблица сверху, панель управления снизу.
        private static void BuildTabLayout(TabPage page, DataGridView grid, FlowLayoutPanel panel)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(8)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));

            grid.Dock = DockStyle.Fill;
            panel.Dock = DockStyle.Fill;
            panel.AutoScroll = true;
            panel.WrapContents = true;
            panel.FlowDirection = FlowDirection.LeftToRight;
            panel.Padding = new Padding(5);

            layout.Controls.Add(grid, 0, 0);
            layout.Controls.Add(panel, 0, 1);
            page.Controls.Add(layout);
        }

        // Создание поля ввода с подписью.
        private static void AddField(FlowLayoutPanel panel, string caption, Control control)
        {
            var field = new Panel
            {
                Width = 220,
                Height = 58,
                Margin = new Padding(5)
            };

            var label = new Label
            {
                Text = caption,
                Dock = DockStyle.Top,
                Height = 22
            };

            control.Dock = DockStyle.Bottom;
            control.Width = 210;

            field.Controls.Add(control);
            field.Controls.Add(label);
            panel.Controls.Add(field);
        }

        private static void AddSection(FlowLayoutPanel panel, string title)
        {
            panel.Controls.Add(new Label
            {
                Text = title,
                Width = 1050,
                Height = 25,
                Margin = new Padding(5, 12, 5, 2),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            });
        }

        private static void AddControls(FlowLayoutPanel panel, params Control[] controls)
        {
            foreach (var control in controls)
                panel.Controls.Add(control);
        }

        private static DataGridView CreateGrid()
        {
            return new DataGridView
            {
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                Dock = DockStyle.Fill
            };
        }

        private static NumericUpDown CreateNumber(int min, int max, int value)
        {
            return new NumericUpDown
            {
                Minimum = min,
                Maximum = max,
                Value = value,
                Width = 210,
                ThousandsSeparator = true
            };
        }

        private static NumericUpDown CreateDecimalNumber(decimal min, decimal max, decimal value)
        {
            return new NumericUpDown
            {
                Minimum = min,
                Maximum = max,
                Value = value,
                DecimalPlaces = 1,
                Increment = 0.1m,
                Width = 210
            };
        }

        private static ComboBox CreateCombo(params string[] values)
        {
            var combo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 210
            };
            combo.Items.AddRange(values);
            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
            return combo;
        }

        private static Button CreateButton(string text)
        {
            return new Button
            {
                Text = text,
                Width = 190,
                Height = 34,
                Margin = new Padding(5)
            };
        }
    }
}
