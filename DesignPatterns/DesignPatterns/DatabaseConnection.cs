using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns
{
    internal class DatabaseConnection
    {
        // Static instance 
        private static DatabaseConnection? instance;

        // Private constructor 
        private DatabaseConnection()
        {
            Console.WriteLine("Database Connected!");
        }

        // Public method to access instance 
        public static DatabaseConnection GetInstance()
        {
            if (instance == null)
            {
                instance = new DatabaseConnection();
            }

            return instance;
        }
        public void ShowMessage()
        {
            Console.WriteLine("Using Database Connection");
        }
    }
}
