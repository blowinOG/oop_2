using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab2
{
    public partial class Form1 : Form
    {
        private FileSystemWatcher? dbWatcher;

        public Form1()
        {
            InitializeComponent();

            // При запуске создаём таблицы, настраиваем списки и загружаем данные.
            DatabaseHelper.InitializeDatabase();
            SetupDataGridViews();
            SubscribeEvents();
            LoadAllTabs();
            StartDatabaseWatcher();
        }


        // Настройка столбцов таблиц. Первый столбец хранит ID и скрыт от пользователя.
        private void SetupDataGridViews()
        {
            dgvRifles.Columns.Clear();
            dgvRifles.Columns.Add("Id", "Id");
            dgvRifles.Columns.Add("Name", "Название");
            dgvRifles.Columns.Add("Caliber", "Калибр");
            dgvRifles.Columns.Add("Capacity", "Вместимость");
            dgvRifles.Columns.Add("Ammo", "Патронов");
            dgvRifles.Columns.Add("Range", "Дальность поражения");
            dgvRifles.Columns.Add("Slots", "Обвесы");
            dgvRifles.Columns.Add("Mode", "Режим");
            dgvRifles.Columns.Add("Magazine", "Магазин");
            dgvRifles.Columns.Add("Bayonet", "Штык-нож");
            dgvRifles.Columns.Add("Stock", "Приклад");
            dgvRifles.Columns[0].Visible = false;

            dgvPistols.Columns.Clear();
            dgvPistols.Columns.Add("Id", "Id");
            dgvPistols.Columns.Add("Name", "Название");
            dgvPistols.Columns.Add("Caliber", "Калибр");
            dgvPistols.Columns.Add("Capacity", "Вместимость");
            dgvPistols.Columns.Add("Ammo", "Патронов");
            dgvPistols.Columns.Add("Cartridge", "Тип патрона");
            dgvPistols.Columns.Add("ShotDuration", "Выстрел, с");
            dgvPistols.Columns.Add("ReloadDuration", "Перезарядка, с");
            dgvPistols.Columns.Add("Grip", "Позиция хвата");
            dgvPistols.Columns[0].Visible = false;
        }

        // Подписка на события элементов интерфейса.
        private void SubscribeEvents()
        {
            btnRifleAdd.Click += btnRifleAdd_Click;
            btnRifleUpdate.Click += btnRifleUpdate_Click;
            btnRifleDelete.Click += btnRifleDelete_Click;
            btnRifleClear.Click += (_, _) => ClearRifleFields();
            btnRifleShootSingle.Click += (_, _) => RifleShoot(FireMode.Single);
            btnRifleShootBurst.Click += (_, _) => RifleShoot(FireMode.Burst);
            btnRifleReload.Click += (_, _) => RifleReload(MagazineType.Standard);
            btnRifleReloadExtended.Click += (_, _) => RifleReload(MagazineType.Extended);
            btnRifleToggleBayonet.Click += btnRifleToggleBayonet_Click;
            btnRifleToggleStock.Click += btnRifleToggleStock_Click;
            dgvRifles.SelectionChanged += dgvRifles_SelectionChanged;

            btnPistolAdd.Click += btnPistolAdd_Click;
            btnPistolUpdate.Click += btnPistolUpdate_Click;
            btnPistolDelete.Click += btnPistolDelete_Click;
            btnPistolClear.Click += (_, _) => ClearPistolFields();
            btnPistolShootSingle.Click += async (_, _) => await PistolShoot(FireMode.Single);
            btnPistolShootBurst.Click += async (_, _) => await PistolShoot(FireMode.Burst);
            btnPistolReload.Click += async (_, _) => await PistolReload(false);
            btnPistolReloadExtended.Click += async (_, _) => await PistolReload(true);
            btnPistolGrip.Click += btnPistolGrip_Click;
            btnPistolTrajectory.Click += btnPistolTrajectory_Click;
            dgvPistols.SelectionChanged += dgvPistols_SelectionChanged;
        }

        private void LoadAllTabs()
        {
            LoadRifles();
            LoadPistols();
        }
        
        private void StartDatabaseWatcher()
        {
            dbWatcher = new FileSystemWatcher(AppContext.BaseDirectory, "firearms.db*")
            {
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.FileName,
                EnableRaisingEvents = true
            };

            FileSystemEventHandler onChanged = (_, _) =>
            {
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke(new Action(async () =>
                {
                    await Task.Delay(150);
                    try { LoadAllTabs(); } catch { }
                }));
            };

            dbWatcher.Changed += onChanged;
            dbWatcher.Created += onChanged;
            dbWatcher.Renamed += (_, e) => onChanged(this, e);
        }

        // Загрузка записей винтовок в DataGridView.
        private void LoadRifles()
        {
            // Запоминаем выбранную запись, чтобы после действия не приходилось
            // выбирать ту же винтовку повторно.
            int selectedId = GetSelectedId(dgvRifles);
            dgvRifles.Rows.Clear();

            foreach (var rifle in DatabaseHelper.GetRifles())
            {
                dgvRifles.Rows.Add(
                    rifle.Id,
                    rifle.Name,
                    rifle.Caliber,
                    rifle.MagazineCapacity,
                    rifle.Ammo,
                    rifle.EffectiveRange,
                    rifle.AttachmentSlots,
                    rifle.FireMode == "Burst" ? "Очередь" : "Одиночный",
                    rifle.MagazineType == "Extended" ? "Увеличенный" : "Обычный",
                    rifle.BayonetAttached ? "Да" : "Нет",
                    rifle.StockAttached ? "Установлен" : "Отсоединён");
            }

            RestoreSelectedRow(dgvRifles, selectedId);
        }

        // Загрузка записей пистолетов в DataGridView.
        private void LoadPistols()
        {
            int selectedId = GetSelectedId(dgvPistols);
            dgvPistols.Rows.Clear();

            foreach (var pistol in DatabaseHelper.GetPistols())
            {
                dgvPistols.Rows.Add(
                    pistol.Id,
                    pistol.Name,
                    pistol.Caliber,
                    pistol.MagazineCapacity,
                    pistol.Ammo,
                    pistol.CartridgeType,
                    pistol.ShotDuration.ToString("0.0"),
                    pistol.ReloadDuration.ToString("0.0"),
                    pistol.GripPosition);
            }

            RestoreSelectedRow(dgvPistols, selectedId);
        }

        // Восстанавливаем выделение строки по её идентификатору после обновления таблицы.
        private static void RestoreSelectedRow(DataGridView grid, int id)
        {
            if (id < 0)
                return;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (Convert.ToInt32(row.Cells[0].Value) == id)
                {
                    row.Selected = true;
                    if (row.Cells.Count > 1)
                        grid.CurrentCell = row.Cells[1];
                    return;
                }
            }
        }

        private int GetSelectedId(DataGridView grid)
        {
            // После ClearSelection() CurrentRow может остаться прежним.
            // Поэтому проверяем именно наличие выделенной строки.
            if (grid.SelectedRows.Count == 0 ||
                grid.SelectedRows[0].Cells[0].Value == null)
                return -1;

            return Convert.ToInt32(grid.SelectedRows[0].Cells[0].Value);
        }

        private bool RequireSelection(DataGridView grid, string message = "Сначала выберите запись в таблице.")
        {
            if (GetSelectedId(grid) >= 0)
                return false;

            MessageBox.Show(message, "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return true;
        }

        private static bool IsEmpty(string value, string fieldName)
        {
            if (!string.IsNullOrWhiteSpace(value))
                return false;

            MessageBox.Show($"Поле «{fieldName}» не должно быть пустым.",
                "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return true;
        }

        private static bool ConfirmDelete(string text)
        {
            return MessageBox.Show(text, "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // Создание объекта винтовки по значениям полей формы.
        private Rifles ReadRifleFields()
        {
            if (IsEmpty(txtRifleName.Text.Trim(), "Название"))
                throw new InvalidOperationException("Не заполнено название.");
            if (IsEmpty(txtRifleCaliber.Text.Trim(), "Калибр"))
                throw new InvalidOperationException("Не заполнен калибр.");

            var rifle = new Rifles(
                txtRifleName.Text.Trim(),
                txtRifleCaliber.Text.Trim(),
                (int)nudRifleCapacity.Value,
                (int)nudRifleRange.Value,
                (int)nudRifleSlots.Value);

            rifle.setFireMode(cmbRifleMode.SelectedIndex == 1
                ? FireMode.Burst : FireMode.Single);
            rifle.setMagazineType(cmbRifleMagazine.SelectedIndex == 1
                ? MagazineType.Extended : MagazineType.Standard);

            return rifle;
        }

        // CRUD: добавление винтовки.
        private void btnRifleAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                Rifles rifle = ReadRifleFields();
                DatabaseHelper.AddRifle(rifle);
                LoadRifles();
                ClearRifleFields();
                MessageBox.Show("Штурмовая винтовка добавлена.",
                    "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // CRUD: изменение выбранной винтовки.
        private void btnRifleUpdate_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvRifles)) return;

            try
            {
                int id = GetSelectedId(dgvRifles);
                Rifles rifle = ReadRifleFields();
                DatabaseHelper.UpdateRifle(id, rifle);
                LoadRifles();
                ClearRifleFields();
                MessageBox.Show("Данные винтовки изменены.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // CRUD: удаление выбранной винтовки.
        private void btnRifleDelete_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvRifles)) return;

            if (ConfirmDelete("Удалить выбранную штурмовую винтовку?"))
            {
                DatabaseHelper.DeleteRifle(GetSelectedId(dgvRifles));
                ClearRifleFields();
                LoadRifles();
            }
        }

        private void dgvRifles_SelectionChanged(object? sender, EventArgs e)
        {
            int id = GetSelectedId(dgvRifles);
            if (id < 0) return;

            var rifle = DatabaseHelper.GetRifles().FirstOrDefault(r => r.Id == id);
            if (rifle.Id == 0) return;

            txtRifleName.Text = rifle.Name;
            txtRifleCaliber.Text = rifle.Caliber;
            nudRifleCapacity.Value = rifle.MagazineCapacity;
            nudRifleRange.Value = rifle.EffectiveRange;
            nudRifleSlots.Value = rifle.AttachmentSlots;
            cmbRifleMode.SelectedIndex = rifle.FireMode == "Burst" ? 1 : 0;
            cmbRifleMagazine.SelectedIndex = rifle.MagazineType == "Extended" ? 1 : 0;
        }

        private Rifles GetSelectedRifle()
        {
            int id = GetSelectedId(dgvRifles);
            var data = DatabaseHelper.GetRifles().FirstOrDefault(r => r.Id == id);

            if (id < 0 || data.Id == 0)
                throw new InvalidOperationException("Сначала выберите винтовку.");

            var rifle = new Rifles(data.Name, data.Caliber, data.MagazineCapacity,
                data.EffectiveRange, data.AttachmentSlots);

            rifle.setAmmo(data.Ammo);
            rifle.setFireMode(data.FireMode == "Burst" ? FireMode.Burst : FireMode.Single);
            rifle.setMagazineType(data.MagazineType == "Extended"
                ? MagazineType.Extended : MagazineType.Standard);

            if (data.BayonetAttached) rifle.attachBayonet();
            if (!data.StockAttached) rifle.detachStock();

            return rifle;
        }

        private void SaveRifleState(int id, Rifles rifle)
        {
            DatabaseHelper.UpdateRifleState(id, rifle);
            LoadRifles();
        }

        private void RifleShoot(FireMode mode)
        {
            if (RequireSelection(dgvRifles)) return;

            try
            {
                int id = GetSelectedId(dgvRifles);
                Rifles rifle = GetSelectedRifle();
                string message = rifle.shoot(mode);
                SaveRifleState(id, rifle);

                MessageBox.Show(message, "Имитация выстрела",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RifleReload(MagazineType type)
        {
            if (RequireSelection(dgvRifles)) return;

            try
            {
                int id = GetSelectedId(dgvRifles);
                Rifles rifle = GetSelectedRifle();
                string message = rifle.reload(type);
                SaveRifleState(id, rifle);

                MessageBox.Show(message, "Перезарядка",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Переключаем состояние штык-ножа: примкнут / отсоединён.
        private void btnRifleToggleBayonet_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvRifles)) return;

            try
            {
                int id = GetSelectedId(dgvRifles);
                Rifles rifle = GetSelectedRifle();
                string message = rifle.toggleBayonet();

                SaveRifleState(id, rifle);
                MessageBox.Show(message, "Состояние штык-ножа",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Переключаем состояние приклада: установлен / отсоединён.
        private void btnRifleToggleStock_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvRifles)) return;

            try
            {
                int id = GetSelectedId(dgvRifles);
                Rifles rifle = GetSelectedRifle();
                string message = rifle.toggleStock();

                SaveRifleState(id, rifle);
                MessageBox.Show(message, "Состояние приклада",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearRifleFields()
        {
            txtRifleName.Clear();
            txtRifleCaliber.Clear();
            nudRifleCapacity.Value = 30;
            nudRifleRange.Value = 400;
            nudRifleSlots.Value = 4;
            cmbRifleMode.SelectedIndex = 0;
            cmbRifleMagazine.SelectedIndex = 0;
            dgvRifles.ClearSelection();
        }

        // Создание объекта пистолета по данным формы.
        private Pistols ReadPistolFields()
        {
            if (IsEmpty(txtPistolName.Text.Trim(), "Название"))
                throw new InvalidOperationException("Не заполнено название.");
            if (IsEmpty(txtPistolCaliber.Text.Trim(), "Калибр"))
                throw new InvalidOperationException("Не заполнен калибр.");
            if (IsEmpty(txtPistolCartridge.Text.Trim(), "Тип патрона"))
                throw new InvalidOperationException("Не заполнен тип патрона.");

            return new Pistols(
                txtPistolName.Text.Trim(),
                txtPistolCaliber.Text.Trim(),
                (int)nudPistolCapacity.Value,
                txtPistolCartridge.Text.Trim(),
                (double)nudPistolShotDuration.Value,
                (double)nudPistolReloadDuration.Value,
                cmbPistolGrip.Text);
        }

        private void btnPistolAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                Pistols pistol = ReadPistolFields();
                DatabaseHelper.AddPistol(pistol);
                LoadPistols();
                ClearPistolFields();
                MessageBox.Show("Пистолет добавлен.",
                    "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPistolUpdate_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvPistols)) return;

            try
            {
                int id = GetSelectedId(dgvPistols);
                Pistols pistol = ReadPistolFields();
                DatabaseHelper.UpdatePistol(id, pistol);
                LoadPistols();
                ClearPistolFields();
                MessageBox.Show("Данные пистолета изменены.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPistolDelete_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvPistols)) return;

            if (ConfirmDelete("Удалить выбранный пистолет?"))
            {
                DatabaseHelper.DeletePistol(GetSelectedId(dgvPistols));
                ClearPistolFields();
                LoadPistols();
            }
        }

        private void dgvPistols_SelectionChanged(object? sender, EventArgs e)
        {
            int id = GetSelectedId(dgvPistols);
            if (id < 0) return;

            var pistol = DatabaseHelper.GetPistols().FirstOrDefault(p => p.Id == id);
            if (pistol.Id == 0) return;

            txtPistolName.Text = pistol.Name;
            txtPistolCaliber.Text = pistol.Caliber;
            nudPistolCapacity.Value = pistol.MagazineCapacity;
            txtPistolCartridge.Text = pistol.CartridgeType;
            nudPistolShotDuration.Value = ClampDecimal((decimal)pistol.ShotDuration,
                nudPistolShotDuration);
            nudPistolReloadDuration.Value = ClampDecimal((decimal)pistol.ReloadDuration,
                nudPistolReloadDuration);
            cmbPistolGrip.Text = pistol.GripPosition;
        }

        private Pistols GetSelectedPistol()
        {
            int id = GetSelectedId(dgvPistols);
            var data = DatabaseHelper.GetPistols().FirstOrDefault(p => p.Id == id);

            if (id < 0 || data.Id == 0)
                throw new InvalidOperationException("Сначала выберите пистолет.");

            var pistol = new Pistols(data.Name, data.Caliber, data.MagazineCapacity,
                data.CartridgeType, data.ShotDuration, data.ReloadDuration, data.GripPosition);
            pistol.setAmmo(data.Ammo);
            pistol.setMagazineType(data.MagazineType == "Extended"
                ? MagazineType.Extended : MagazineType.Standard);
            return pistol;
        }

        // Показываем отдельное окно операции. Сначала пользователь видит процесс,
        // а после заданной в характеристиках задержки — результат.
        private Task ShowTimedOperationAsync(
            string title,
            string progressText,
            double durationSeconds,
            Func<string> completeOperation)
        {
            using var statusForm = new Form
            {
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ControlBox = false,
                ShowInTaskbar = false,
                ClientSize = new Size(440, 145),
                Font = Font
            };

            var statusLabel = new Label
            {
                Text = progressText,
                Dock = DockStyle.Top,
                Height = 95,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(12)
            };

            var closeButton = new Button
            {
                Text = "Закрыть",
                Width = 110,
                Height = 30,
                Enabled = false,
                Left = (statusForm.ClientSize.Width - 110) / 2,
                Top = 105
            };

            closeButton.Click += (_, _) => statusForm.Close();
            statusForm.Controls.Add(statusLabel);
            statusForm.Controls.Add(closeButton);

            statusForm.Shown += async (_, _) =>
            {
                try
                {
                    // Ожидание не блокирует интерфейс главной формы.
                    await Task.Delay(TimeSpan.FromSeconds(Math.Max(0.1, durationSeconds)));
                    statusLabel.Text = completeOperation();
                }
                catch (Exception ex)
                {
                    statusLabel.Text = $"Операция не выполнена:\n{ex.Message}";
                }

                closeButton.Enabled = true;
            };

            statusForm.ShowDialog(this);
            return Task.CompletedTask;
        }

        // Имитация одиночного выстрела или очереди с учётом времени из характеристик.
        private async Task PistolShoot(FireMode mode)
        {
            if (RequireSelection(dgvPistols)) return;

            try
            {
                int id = GetSelectedId(dgvPistols);
                Pistols pistol = GetSelectedPistol();

                if (pistol.getAmmo() <= 0)
                {
                    MessageBox.Show("Магазин пуст. Сначала выполните перезарядку.",
                        "Невозможно выполнить выстрел",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool isBurst = mode == FireMode.Burst;
                string title = isBurst ? "Выстрел очередью" : "Одиночный выстрел";
                string progress = isBurst
                    ? "Производится стрельба очередью..."
                    : "Производится одиночный выстрел...";

                await ShowTimedOperationAsync(
                    title,
                    progress,
                    pistol.getShotDuration(),
                    () =>
                    {
                        string result = pistol.shoot(mode);
                        DatabaseHelper.UpdatePistolState(id, pistol);
                        LoadPistols();
                        return result;
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Перезарядка отображается как процесс и завершается по истечении заданного времени.
        private async Task PistolReload(bool extended)
        {
            if (RequireSelection(dgvPistols)) return;

            try
            {
                int id = GetSelectedId(dgvPistols);
                Pistols pistol = GetSelectedPistol();

                string title = extended
                    ? "Перезарядка (увеличенный магазин)"
                    : "Перезарядка (обычный магазин)";

                await ShowTimedOperationAsync(
                    title,
                    "Пистолет перезаряжается...",
                    pistol.getReloadDuration(),
                    () =>
                    {
                        string result = pistol.reload(extended);
                        DatabaseHelper.UpdatePistolState(id, pistol);
                        LoadPistols();
                        return result;
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        // Позиция хвата переключается по кругу внутри класса Pistols.
        private void btnPistolGrip_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvPistols)) return;

            try
            {
                int id = GetSelectedId(dgvPistols);
                Pistols pistol = GetSelectedPistol();
                string message = pistol.changeGripPosition();

                DatabaseHelper.UpdatePistol(id, pistol);
                LoadPistols();
                MessageBox.Show(message, "Позиция хвата",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Учебный расчёт использует фиксированные исходные данные:
        // скорость 300 м/с и угол 30 градусов.
        private void btnPistolTrajectory_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvPistols)) return;

            try
            {
                Pistols pistol = GetSelectedPistol();

                const double initialSpeed = 300.0;
                const double angleDegrees = 30.0;
                double distance = pistol.calculateTrajectory(initialSpeed, angleDegrees);

                MessageBox.Show(
                    $"Исходные данные:\n" +
                    $"Калибр: {pistol.getCaliber()}\n" +
                    $"Начальная скорость: {initialSpeed:0} м/с\n" +
                    $"Угол: {angleDegrees:0} градусов\n\n" +
                    $"Теоретическая дальность: {distance:0} м.",
                    "Расчёт траектории полёта пули",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearPistolFields()
        {
            txtPistolName.Clear();
            txtPistolCaliber.Clear();
            nudPistolCapacity.Value = 15;
            txtPistolCartridge.Clear();
            nudPistolShotDuration.Value = 0.5m;
            nudPistolReloadDuration.Value = 1.5m;
            cmbPistolGrip.SelectedIndex = 0;
            dgvPistols.ClearSelection();
        }

        private static decimal ClampDecimal(decimal value, NumericUpDown control)
        {
            if (value < control.Minimum) return control.Minimum;
            if (value > control.Maximum) return control.Maximum;
            return value;
        }
    }
}
