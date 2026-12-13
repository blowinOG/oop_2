using System;

namespace Lab2
{
    // Дочерний класс «Пистолет».
    public class Pistols : Weapon
    {
        private string cartridgeType;
        private double shotDuration;
        private double reloadDuration;
        private string gripPosition;
        private MagazineType magazineType;

        public Pistols() : base()
        {
            cartridgeType = "Не указан";
            shotDuration = 0.5;
            reloadDuration = 1.5;
            gripPosition = "Одной рукой";
            magazineType = MagazineType.Standard;
        }

        public Pistols(string name, string caliber, int magazineCapacity,
            string cartridgeType, double shotDuration, double reloadDuration,
            string gripPosition)
            : base(name, caliber, magazineCapacity)
        {
            this.cartridgeType = cartridgeType;
            this.shotDuration = shotDuration;
            this.reloadDuration = reloadDuration;
            this.gripPosition = gripPosition;
            magazineType = MagazineType.Standard;
        }

        // Методы доступа к собственным характеристикам пистолета.
        public string getCartridgeType() => cartridgeType;
        public double getShotDuration() => shotDuration;
        public double getReloadDuration() => reloadDuration;
        public string getGripPosition() => gripPosition;
        public MagazineType getMagazineType() => magazineType;

        public void setCartridgeType(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Укажите тип патрона.");
            cartridgeType = value.Trim();
        }

        public void setShotDuration(double value)
        {
            if (value <= 0 || value > 30)
                throw new ArgumentOutOfRangeException(nameof(value));
            shotDuration = value;
        }

        public void setReloadDuration(double value)
        {
            if (value <= 0 || value > 60)
                throw new ArgumentOutOfRangeException(nameof(value));
            reloadDuration = value;
        }

        public void setMagazineType(MagazineType value) => magazineType = value;

        // Переопределённый метод выполняет одиночный выстрел по умолчанию.
        public override string shoot()
        {
            return shoot(FireMode.Single);
        }

        // Перегруженный метод имитирует одиночный выстрел или очередь до трёх выстрелов.
        public string shoot(FireMode mode)
        {
            if (getAmmo() <= 0)
                return $"{name}: магазин пуст. Требуется перезарядка.";

            int shots = mode == FireMode.Burst ? Math.Min(3, getAmmo()) : 1;
            setAmmo(getAmmo() - shots);

            string modeText = mode == FireMode.Burst ? "очередью" : "одиночно";
            return $"{name}: выполнена имитация выстрела {modeText}. " +
                   $"Условное количество выстрелов: {shots}. " +
                   $"Длительность имитации: {shotDuration:0.0} с. Осталось патронов: {getAmmo()}.";
        }

        // Переопределённый метод перезарядки пистолета (обычный магазин).
        public override string reload()
        {
            return reload(false);
        }

        // Перегруженный метод перезарядки: меняет и вместимость, и боезапас (+5 для увеличенного).
        public string reload(bool extended)
        {
            int standardCapacity = magazineType == MagazineType.Extended
                ? Math.Max(1, getMagazineCapacity() - 5)
                : getMagazineCapacity();

            magazineType = extended ? MagazineType.Extended : MagazineType.Standard;
            int newCapacity = extended
                ? standardCapacity + 5
                : standardCapacity;

            setMagazineCapacity(newCapacity);
            setAmmo(newCapacity);

            string typeText = extended ? "увеличенный" : "обычный";

            return $"{name}: перезарядка завершена ({typeText} магазин). " +
                   $"Вместимость и патроны: {getAmmo()}. Имитация длительности: {reloadDuration:0.0} с.";
        }

        // Собственный метод: изменение позиции хвата.
        public string changeGripPosition(string position)
        {
            if (string.IsNullOrWhiteSpace(position))
                throw new ArgumentException("Позиция хвата не задана.");

            gripPosition = position.Trim();
            return $"{name}: позиция хвата изменена на «{gripPosition}».";
        }

        // Переключение хвата: Одной рукой, Двумя руками .
        public string changeGripPosition()
        {
            string[] positions = { "Одной рукой", "Двумя руками" };
            int currentIndex = Array.IndexOf(positions, gripPosition);

            int nextIndex = (currentIndex + 1) % positions.Length;
            gripPosition = positions[nextIndex];

            return $"{name}: позиция хвата изменена на «{gripPosition}».";
        }

        // Учебный расчёт дальности полёта тела под углом без сопротивления воздуха.
        public double calculateTrajectory(double initialSpeed, double angleDegrees)
        {
            if (initialSpeed <= 0)
                throw new ArgumentOutOfRangeException(nameof(initialSpeed));

            if (angleDegrees <= 0 || angleDegrees >= 90)
                throw new ArgumentOutOfRangeException(nameof(angleDegrees),
                    "Угол должен быть больше 0 и меньше 90 градусов.");

            const double gravity = 9.81;
            double angleRadians = angleDegrees * Math.PI / 180.0;

            return initialSpeed * initialSpeed *
                   Math.Sin(2 * angleRadians) / gravity;
        }

        // Вывод характеристик пистолета.
        public override string showStats()
        {
            return
                "Тип: Пистолет\n" +
                $"Название: {getName()}\n" +
                $"Калибр: {getCaliber()}\n" +
                $"Вместимость магазина: {getMagazineCapacity()}\n" +
                $"Текущий боезапас: {getAmmo()}\n" +
                $"Тип патрона: {cartridgeType}\n" +
                $"Длительность выстрела (имитация): {shotDuration:0.0} с\n" +
                $"Длительность перезарядки (имитация): {reloadDuration:0.0} с\n" +
                $"Позиция хвата: {gripPosition}";
        }
    }
}
