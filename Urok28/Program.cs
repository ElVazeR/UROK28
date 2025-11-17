using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using HWSQL2;

namespace HWSQL2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DBWorker dbWorker = new DBWorker("example.db");

            dbWorker.AddRecord("Запись №1");
            dbWorker.AddRecord("Запись №2");

            dbWorker.ReadAllRecords();
        }
    }
}