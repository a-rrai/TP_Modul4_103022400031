// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

namespace TP_Modul4_103022400031
{
    public class KodePos
    {
        private static Dictionary<string, string> tabelKodePos = new Dictionary<string, string>()
        {
            {"Batununggal", "40266"},
            {"Kujangsari",  "40287"},
            {"Mengger",     "40267"},
            {"Wates",       "40256"},
            {"Cijaura",     "40287"},
            {"Jatisari",    "40286"},
            {"Margasari",   "40286"},
            {"Sekejati",    "40286"},
            {"Kebonwaru",   "40272"},
            {"Maleer",      "40274"}
        };

        public static string getKodePos(string kelurahan)
        {
            if (tabelKodePos.ContainsKey(kelurahan))
            {
                return tabelKodePos[kelurahan];
            }
            return "Kode pos tidak ditemukan";
        }    
    }
    public class DoorMachine
    {
        public enum DoorState { Terkunci, Terbuka };

        private DoorState currentState = DoorState.Terkunci;

        public void ExecuteCommand(string command)
        {
            if (command == "BukaPintu")
            {
                currentState = DoorState.Terbuka;
                Console.WriteLine("Pintu tidak terkunci");
            }
            else if (command == "KunciPintu")
            {
                currentState = DoorState.Terkunci;
                Console.WriteLine("Pintu terkunci");
            }
        }
    }

    public class Utama
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Kode Pos ===");
            string kel = "Batununggal";
            Console.WriteLine($"Kelurahan: {kel} | Kode Pos: {KodePos.getKodePos(kel)}");

            Console.WriteLine();

            Console.WriteLine("=== Pintu ===");
            DoorMachine pintu = new DoorMachine();

            pintu.ExecuteCommand("BukaPintu");
            pintu.ExecuteCommand("KunciPintu");

            Console.ReadLine();
        }
    }
}