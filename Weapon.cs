using System;

namespace Lab2
{
    // Абстрактный родительский класс. Общие поля и методы для всех видов оружия.
    public abstract class Weapon
    {
        protected string name;
        private string caliber;
        private int magazineCapacity;
        private int ammo;

        // Конструктор по умолчанию нужен для создания объекта с начальными значениями.
        protected Weapon()
        {
            name = "Неизвестное оружие";
            caliber = "Не указан";
            magazineCapacity = 1;
            ammo = 0;
        }

        // Основной конструктор задаёт общие характеристики оружия.
        protected Weapon(string name, string caliber, int magazineCapacity)
        {
            this.name = name;
            this.caliber = caliber;
            this.magazineCapacity = magazineCapacity;
            ammo = magazineCapacity;
        }

        // Методы get/set обеспечивают доступ к закрытым полям класса.
        public string getName() => name;
        public string getCaliber() => caliber;
        public int getMagazineCapacity() => magazineCapacity;
        public int getAmmo() => ammo;

        public void setName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Введите название оружия.");

            name = value.Trim();
        }

        public void setCaliber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Введите калибр.");

            caliber = value.Trim();
        }

        public void setMagazineCapacity(int value)
        {
            if (value < 1 || value > 500)
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Вместимость магазина должна быть от 1 до 500.");

            magazineCapacity = value;

            // Если вместимость уменьшили, текущее количество патронов
            // не должно превышать новую вместимость обычного магазина.
            if (ammo > magazineCapacity)
                ammo = magazineCapacity;
        }

        public void setAmmo(int value)
        {
            if (value < 0 || value > 1000)
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Количество патронов должно быть от 0 до 1000.");

            ammo = value;
        }

        // Виртуальный метод выстрела. В дочерних классах поведение уточняется.
        public virtual string shoot()
        {
            if (ammo <= 0)
                return $"{name}: магазин пуст. Требуется перезарядка.";

            ammo--;
            return $"{name}: выполнена имитация выстрела. Осталось патронов: {ammo}.";
        }

        // Виртуальный метод перезарядки.
        public virtual string reload()
        {
            ammo = magazineCapacity;
            return $"{name}: магазин перезаряжен. Патронов: {ammo}.";
        }

        // Каждый дочерний класс самостоятельно формирует описание характеристик.
        public abstract string showStats();
    }
}
