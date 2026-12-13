using System;

namespace Lab2
{
    // Режимы стрельбы штурмовой винтовки.
    public enum FireMode
    {
        Single,
        Burst
    }

    // Типы магазинов, используемые в учебной имитации.
    public enum MagazineType
    {
        Standard,
        Extended
    }

    // Дочерний класс «Штурмовая винтовка».
    public class Rifles : Weapon
    {
        private int effectiveRange;
        private int attachmentSlots;
        private FireMode fireMode;
        private MagazineType magazineType;
        private bool bayonetAttached;
        private bool stockAttached;

        public Rifles() : base()
        {
            effectiveRange = 0;
            attachmentSlots = 0;
            fireMode = FireMode.Single;
            magazineType = MagazineType.Standard;
            bayonetAttached = false;
            stockAttached = true;
        }

        public Rifles(string name, string caliber, int magazineCapacity,
            int effectiveRange, int attachmentSlots)
            : base(name, caliber, magazineCapacity)
        {
            this.effectiveRange = effectiveRange;
            this.attachmentSlots = attachmentSlots;
            fireMode = FireMode.Single;
            magazineType = MagazineType.Standard;
            bayonetAttached = false;
            stockAttached = true;
        }

        // Доступ к собственным полям класса.
        public int getEffectiveRange() => effectiveRange;
        public int getAttachmentSlots() => attachmentSlots;
        public FireMode getFireMode() => fireMode;
        public MagazineType getMagazineType() => magazineType;
        public bool getBayonetAttached() => bayonetAttached;
        public bool getStockAttached() => stockAttached;

        public void setEffectiveRange(int value)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value));
            effectiveRange = value;
        }

        public void setAttachmentSlots(int value)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value));
            attachmentSlots = value;
        }

        public void setFireMode(FireMode value) => fireMode = value;
        public void setMagazineType(MagazineType value) => magazineType = value;

        // Переопределённый метод выполняет одиночный выстрел по умолчанию.
        public override string shoot()
        {
            return shoot(FireMode.Single);
        }

        // Перегруженный метод имитирует одиночный выстрел или очередь до трёх выстрелов.
        public string shoot(FireMode mode)
        {
            fireMode = mode;

            if (getAmmo() <= 0)
                return $"{name}: магазин пуст. Требуется перезарядка.";

            int shots = mode == FireMode.Burst ? Math.Min(3, getAmmo()) : 1;
            setAmmo(getAmmo() - shots);

            string modeText = mode == FireMode.Burst ? "очередью" : "одиночно";
            return $"{name}: выполнена имитация выстрела {modeText}. " +
                   $"Условное количество выстрелов: {shots}. Осталось патронов: {getAmmo()}.";
        }

        // Переопределённая перезарядка использует обычный магазин.
        public override string reload()
        {
            return reload(MagazineType.Standard);
        }

        // Перегруженный метод: меняет и вместимость, и боезапас относительно текущего состояния магазина.
        public string reload(MagazineType type)
        {
            int standardCapacity = magazineType == MagazineType.Extended
                ? Math.Max(1, getMagazineCapacity() - 10)
                : getMagazineCapacity();

            magazineType = type;
            int newCapacity = type == MagazineType.Extended
                ? standardCapacity + 10
                : standardCapacity;

            setMagazineCapacity(newCapacity);
            setAmmo(newCapacity);

            string typeText = type == MagazineType.Extended
                ? "увеличенный"
                : "обычный";

            return $"{name}: выполнена имитация перезарядки ({typeText} магазин). " +
                   $"Вместимость и патроны: {getAmmo()}.";
        }

        // Собственный метод дочернего класса.
        public string attachBayonet()
        {
            bayonetAttached = true;
            return $"{name}: штык-нож примкнут.";
        }

        // Собственный метод дочернего класса.
        public string detachStock()
        {
            stockAttached = false;
            return $"{name}: приклад отсоединён.";
        }

        public string attachStock()
        {
            stockAttached = true;
            return $"{name}: приклад установлен.";
        }

        // Переключение штык-ножа одним действием.
        public string toggleBayonet()
        {
            bayonetAttached = !bayonetAttached;
            return bayonetAttached
                ? $"{name}: штык-нож примкнут."
                : $"{name}: штык-нож отсоединён.";
        }

        // Переключение состояния приклада одним действием.
        public string toggleStock()
        {
            stockAttached = !stockAttached;
            return stockAttached
                ? $"{name}: приклад установлен."
                : $"{name}: приклад отсоединён.";
        }

        // Формирование полной информации о штурмовой винтовке.
        public override string showStats()
        {
            return
                "Тип: Штурмовая винтовка\n" +
                $"Название: {getName()}\n" +
                $"Калибр: {getCaliber()}\n" +
                $"Вместимость магазина: {getMagazineCapacity()}\n" +
                $"Текущий боезапас: {getAmmo()}\n" +
                $"Дальность поражения: {effectiveRange}\n" +
                $"Количество допустимых обвесов: {attachmentSlots}\n" +
                $"Режим: {(fireMode == FireMode.Burst ? "Очередь" : "Одиночный")}\n" +
                $"Магазин: {(magazineType == MagazineType.Extended ? "Увеличенный" : "Обычный")}\n" +
                $"Штык-нож: {(bayonetAttached ? "примкнут" : "не примкнут")}\n" +
                $"Приклад: {(stockAttached ? "установлен" : "отсоединён")}";
        }
    }
}
