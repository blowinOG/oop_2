-- Общая таблица для всех объектов базового класса Weapon.
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Weapons (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Caliber TEXT NOT NULL,
    MagazineCapacity INTEGER NOT NULL,
    Ammo INTEGER NOT NULL DEFAULT 0,
    WeaponType TEXT NOT NULL
);

-- Дополнительные поля дочернего класса Rifles.
CREATE TABLE IF NOT EXISTS Rifles (
    Id INTEGER PRIMARY KEY,
    EffectiveRange INTEGER NOT NULL,
    AttachmentSlots INTEGER NOT NULL,
    FireMode TEXT NOT NULL,
    MagazineType TEXT NOT NULL,
    BayonetAttached INTEGER NOT NULL DEFAULT 0,
    StockAttached INTEGER NOT NULL DEFAULT 1,
    FOREIGN KEY (Id) REFERENCES Weapons(Id) ON DELETE CASCADE
);

-- Дополнительные поля дочернего класса Pistols.
CREATE TABLE IF NOT EXISTS Pistols (
    Id INTEGER PRIMARY KEY,
    CartridgeType TEXT NOT NULL,
    ShotDuration REAL NOT NULL,
    ReloadDuration REAL NOT NULL,
    GripPosition TEXT NOT NULL,
    FOREIGN KEY (Id) REFERENCES Weapons(Id) ON DELETE CASCADE
);
