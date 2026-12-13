using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Lab2
{
    // Класс отвечает за создание базы данных и выполнение SQL-запросов.
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString =
            $"Data Source={Path.Combine(AppContext.BaseDirectory, "firearms.db")}";

        private static SqliteConnection OpenConnection()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            using var pragma = conn.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();

            return conn;
        }

        public static void InitializeDatabase()
        {
            using var conn = OpenConnection();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Weapons (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Caliber TEXT NOT NULL,
                    MagazineCapacity INTEGER NOT NULL,
                    Ammo INTEGER NOT NULL DEFAULT 0,
                    WeaponType TEXT NOT NULL
                );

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

                CREATE TABLE IF NOT EXISTS Pistols (
                    Id INTEGER PRIMARY KEY,
                    CartridgeType TEXT NOT NULL,
                    ShotDuration REAL NOT NULL,
                    ReloadDuration REAL NOT NULL,
                    GripPosition TEXT NOT NULL,
                    MagazineType TEXT NOT NULL DEFAULT 'Standard',
                    FOREIGN KEY (Id) REFERENCES Weapons(Id) ON DELETE CASCADE
                );
            ";
            cmd.ExecuteNonQuery();

            // Миграция для существующей БД, если столбца MagazineType в Pistols ещё нет.
            try
            {
                using var alter = conn.CreateCommand();
                alter.CommandText = "ALTER TABLE Pistols ADD COLUMN MagazineType TEXT NOT NULL DEFAULT 'Standard';";
                alter.ExecuteNonQuery();
            }
            catch
            {
                // Столбец уже существует.
            }

            // Если база новая, добавляем несколько учебных записей для демонстрации.
            SeedDatabase();
        }

        private static void SeedDatabase()
        {
            using (var conn = OpenConnection())
            {
                using var check = conn.CreateCommand();
                check.CommandText = "SELECT COUNT(*) FROM Weapons;";
                if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    return;
            }

            AddRifle(new Rifles("АР-01 (учебная)", "5,56 мм", 30, 400, 4));
            AddRifle(new Rifles("АР-02 (учебная)", "5,45 мм", 30, 350, 3));
            AddPistol(new Pistols("П-01 (учебный)", "9 мм", 15,
                "Учебный", 0.5, 1.5, "Одной рукой"));
            AddPistol(new Pistols("П-02 (учебный)", "9 мм", 12,
                "Учебный", 0.4, 1.8, "Двумя руками"));
        }

        // Получение всех винтовок вместе с их дополнительными характеристиками.
        public static List<(int Id, string Name, string Caliber, int MagazineCapacity,
            int Ammo, int EffectiveRange, int AttachmentSlots, string FireMode,
            string MagazineType, bool BayonetAttached, bool StockAttached)> GetRifles()
        {
            var result = new List<(int, string, string, int, int, int, int,
                string, string, bool, bool)>();

            using var conn = OpenConnection();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT w.Id, w.Name, w.Caliber, w.MagazineCapacity, w.Ammo,
                       r.EffectiveRange, r.AttachmentSlots, r.FireMode,
                       r.MagazineType, r.BayonetAttached, r.StockAttached
                FROM Weapons w
                INNER JOIN Rifles r ON r.Id = w.Id
                ORDER BY w.Id;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add((
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetInt32(3),
                    reader.GetInt32(4),
                    reader.GetInt32(5),
                    reader.GetInt32(6),
                    reader.GetString(7),
                    reader.GetString(8),
                    reader.GetInt32(9) != 0,
                    reader.GetInt32(10) != 0
                ));
            }

            return result;
        }

        // Получение всех пистолетов из связанных таблиц.
        public static List<(int Id, string Name, string Caliber, int MagazineCapacity,
            int Ammo, string CartridgeType, double ShotDuration, double ReloadDuration,
            string GripPosition, string MagazineType)> GetPistols()
        {
            var result = new List<(int, string, string, int, int,
                string, double, double, string, string)>();

            using var conn = OpenConnection();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT w.Id, w.Name, w.Caliber, w.MagazineCapacity, w.Ammo,
                       p.CartridgeType, p.ShotDuration, p.ReloadDuration, p.GripPosition,
                       p.MagazineType
                FROM Weapons w
                INNER JOIN Pistols p ON p.Id = w.Id
                ORDER BY w.Id;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add((
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetInt32(3),
                    reader.GetInt32(4),
                    reader.GetString(5),
                    reader.GetDouble(6),
                    reader.GetDouble(7),
                    reader.GetString(8),
                    reader.GetString(9)
                ));
            }

            return result;
        }

        // Добавление винтовки выполняется транзакцией: общая запись и дочерняя
        public static void AddRifle(Rifles rifle)
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                using var cmd1 = conn.CreateCommand();
                cmd1.Transaction = transaction;
                cmd1.CommandText = @"
                    INSERT INTO Weapons (Name, Caliber, MagazineCapacity, Ammo, WeaponType)
                    VALUES ($name, $caliber, $capacity, $ammo, 'Rifle');
                    SELECT last_insert_rowid();";
                cmd1.Parameters.AddWithValue("$name", rifle.getName());
                cmd1.Parameters.AddWithValue("$caliber", rifle.getCaliber());
                cmd1.Parameters.AddWithValue("$capacity", rifle.getMagazineCapacity());
                cmd1.Parameters.AddWithValue("$ammo", rifle.getAmmo());
                long id = Convert.ToInt64(cmd1.ExecuteScalar());

                using var cmd2 = conn.CreateCommand();
                cmd2.Transaction = transaction;
                cmd2.CommandText = @"
                    INSERT INTO Rifles
                    (Id, EffectiveRange, AttachmentSlots, FireMode, MagazineType,
                     BayonetAttached, StockAttached)
                    VALUES ($id, $range, $slots, $mode, $magazine, $bayonet, $stock);";
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.Parameters.AddWithValue("$range", rifle.getEffectiveRange());
                cmd2.Parameters.AddWithValue("$slots", rifle.getAttachmentSlots());
                cmd2.Parameters.AddWithValue("$mode", rifle.getFireMode().ToString());
                cmd2.Parameters.AddWithValue("$magazine", rifle.getMagazineType().ToString());
                cmd2.Parameters.AddWithValue("$bayonet", rifle.getBayonetAttached() ? 1 : 0);
                cmd2.Parameters.AddWithValue("$stock", rifle.getStockAttached() ? 1 : 0);
                cmd2.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // Изменение общих и дополнительных характеристик винтовки.
        public static void UpdateRifle(int id, Rifles rifle)
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                using var cmd1 = conn.CreateCommand();
                cmd1.Transaction = transaction;
                cmd1.CommandText = @"
                    UPDATE Weapons
                    SET Name=$name, Caliber=$caliber, MagazineCapacity=$capacity
                    WHERE Id=$id;";
                cmd1.Parameters.AddWithValue("$name", rifle.getName());
                cmd1.Parameters.AddWithValue("$caliber", rifle.getCaliber());
                cmd1.Parameters.AddWithValue("$capacity", rifle.getMagazineCapacity());
                cmd1.Parameters.AddWithValue("$id", id);
                cmd1.ExecuteNonQuery();

                using var cmd2 = conn.CreateCommand();
                cmd2.Transaction = transaction;
                cmd2.CommandText = @"
                    UPDATE Rifles
                    SET EffectiveRange=$range, AttachmentSlots=$slots,
                        FireMode=$mode, MagazineType=$magazine
                    WHERE Id=$id;";
                cmd2.Parameters.AddWithValue("$range", rifle.getEffectiveRange());
                cmd2.Parameters.AddWithValue("$slots", rifle.getAttachmentSlots());
                cmd2.Parameters.AddWithValue("$mode", rifle.getFireMode().ToString());
                cmd2.Parameters.AddWithValue("$magazine", rifle.getMagazineType().ToString());
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static void UpdateRifleState(int id, Rifles rifle)
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                using var cmd1 = conn.CreateCommand();
                cmd1.Transaction = transaction;
                cmd1.CommandText = "UPDATE Weapons SET MagazineCapacity=$capacity, Ammo=$ammo WHERE Id=$id;";
                cmd1.Parameters.AddWithValue("$capacity", rifle.getMagazineCapacity());
                cmd1.Parameters.AddWithValue("$ammo", rifle.getAmmo());
                cmd1.Parameters.AddWithValue("$id", id);
                cmd1.ExecuteNonQuery();

                using var cmd2 = conn.CreateCommand();
                cmd2.Transaction = transaction;
                cmd2.CommandText = @"
                    UPDATE Rifles
                    SET FireMode=$mode, MagazineType=$magazine,
                        BayonetAttached=$bayonet, StockAttached=$stock
                    WHERE Id=$id;";
                cmd2.Parameters.AddWithValue("$mode", rifle.getFireMode().ToString());
                cmd2.Parameters.AddWithValue("$magazine", rifle.getMagazineType().ToString());
                cmd2.Parameters.AddWithValue("$bayonet", rifle.getBayonetAttached() ? 1 : 0);
                cmd2.Parameters.AddWithValue("$stock", rifle.getStockAttached() ? 1 : 0);
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static void UpdateRifleAmmo(int id, int ammo)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Weapons SET Ammo=$ammo WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$ammo", ammo);
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        // Удаление из родительской таблицы удаляет дочернюю запись по ON DELETE CASCADE.
        public static void DeleteRifle(int id)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Weapons WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        // Добавление пистолета в родительскую и дочернюю таблицы.
        public static void AddPistol(Pistols pistol)
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                using var cmd1 = conn.CreateCommand();
                cmd1.Transaction = transaction;
                cmd1.CommandText = @"
                    INSERT INTO Weapons (Name, Caliber, MagazineCapacity, Ammo, WeaponType)
                    VALUES ($name, $caliber, $capacity, $ammo, 'Pistol');
                    SELECT last_insert_rowid();";
                cmd1.Parameters.AddWithValue("$name", pistol.getName());
                cmd1.Parameters.AddWithValue("$caliber", pistol.getCaliber());
                cmd1.Parameters.AddWithValue("$capacity", pistol.getMagazineCapacity());
                cmd1.Parameters.AddWithValue("$ammo", pistol.getAmmo());
                long id = Convert.ToInt64(cmd1.ExecuteScalar());

                using var cmd2 = conn.CreateCommand();
                cmd2.Transaction = transaction;
                cmd2.CommandText = @"
                    INSERT INTO Pistols
                    (Id, CartridgeType, ShotDuration, ReloadDuration, GripPosition, MagazineType)
                    VALUES ($id, $cartridge, $shot, $reload, $grip, $magazine);";
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.Parameters.AddWithValue("$cartridge", pistol.getCartridgeType());
                cmd2.Parameters.AddWithValue("$shot", pistol.getShotDuration());
                cmd2.Parameters.AddWithValue("$reload", pistol.getReloadDuration());
                cmd2.Parameters.AddWithValue("$grip", pistol.getGripPosition());
                cmd2.Parameters.AddWithValue("$magazine", pistol.getMagazineType().ToString());
                cmd2.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // Изменение пистолета.
        public static void UpdatePistol(int id, Pistols pistol)
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                using var cmd1 = conn.CreateCommand();
                cmd1.Transaction = transaction;
                cmd1.CommandText = @"
                    UPDATE Weapons
                    SET Name=$name, Caliber=$caliber, MagazineCapacity=$capacity
                    WHERE Id=$id;";
                cmd1.Parameters.AddWithValue("$name", pistol.getName());
                cmd1.Parameters.AddWithValue("$caliber", pistol.getCaliber());
                cmd1.Parameters.AddWithValue("$capacity", pistol.getMagazineCapacity());
                cmd1.Parameters.AddWithValue("$id", id);
                cmd1.ExecuteNonQuery();

                using var cmd2 = conn.CreateCommand();
                cmd2.Transaction = transaction;
                cmd2.CommandText = @"
                    UPDATE Pistols
                    SET CartridgeType=$cartridge, ShotDuration=$shot,
                        ReloadDuration=$reload, GripPosition=$grip
                    WHERE Id=$id;";
                cmd2.Parameters.AddWithValue("$cartridge", pistol.getCartridgeType());
                cmd2.Parameters.AddWithValue("$shot", pistol.getShotDuration());
                cmd2.Parameters.AddWithValue("$reload", pistol.getReloadDuration());
                cmd2.Parameters.AddWithValue("$grip", pistol.getGripPosition());
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static void UpdatePistolState(int id, Pistols pistol)
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                using var cmd1 = conn.CreateCommand();
                cmd1.Transaction = transaction;
                cmd1.CommandText = "UPDATE Weapons SET MagazineCapacity=$capacity, Ammo=$ammo WHERE Id=$id;";
                cmd1.Parameters.AddWithValue("$capacity", pistol.getMagazineCapacity());
                cmd1.Parameters.AddWithValue("$ammo", pistol.getAmmo());
                cmd1.Parameters.AddWithValue("$id", id);
                cmd1.ExecuteNonQuery();

                using var cmd2 = conn.CreateCommand();
                cmd2.Transaction = transaction;
                cmd2.CommandText = "UPDATE Pistols SET MagazineType=$magazine WHERE Id=$id;";
                cmd2.Parameters.AddWithValue("$magazine", pistol.getMagazineType().ToString());
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static void UpdatePistolAmmo(int id, int magazineCapacity, int ammo)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Weapons SET MagazineCapacity=$capacity, Ammo=$ammo WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$capacity", magazineCapacity);
            cmd.Parameters.AddWithValue("$ammo", ammo);
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public static void DeletePistol(int id)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Weapons WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
