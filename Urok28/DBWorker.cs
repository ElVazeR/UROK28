using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HWSQL2
{
    internal class DBWorker
    {
        private string db_name;
        public DBWorker(string filename)
        {
            db_name = filename;

            using (var conn = new SQLiteConnection($"Data Source={db_name};"))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Records (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        timestamp TEXT NOT NULL,
                        comment TEXT
                    );
                ";
                cmd.ExecuteNonQuery();
            }
        }

        public void AddRecord(string comment)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            using (var conn = new SQLiteConnection($"Data Source={db_name};"))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = $"INSERT INTO Records (timestamp, comment) VALUES (@timestamp, @comment);";
                cmd.Parameters.AddWithValue("@timestamp", timestamp);
                cmd.Parameters.AddWithValue("@comment", comment);
                cmd.ExecuteNonQuery();
            }
        }

        public void ReadAllRecords()
        {
            using (var conn = new SQLiteConnection($"Data Source={db_name};"))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT * FROM Records;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"ID: {reader["id"]}, Time: {reader["timestamp"]}, Comment: {reader["comment"]}");
                    }
                }
            }
        }
    }
}