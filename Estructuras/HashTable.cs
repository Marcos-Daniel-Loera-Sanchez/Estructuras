using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estructuras
{
    class HashTable
    {
          static Hashtable CreateTable()
        {
            return new Hashtable
            {
                {1,"A"},
                {2,"B"},
                {3,"C"}
            };
        }

        public static string Show()
        {
            Hashtable table = CreateTable();
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Hash Table");
            sb.AppendLine("----------");

            foreach (DictionaryEntry item in table)
                sb.AppendLine(item.Key + " -> " + item.Value);

            sb.AppendLine();
            sb.AppendLine("Size: " + table.Count);
            sb.AppendLine("Collision Handling: Chaining");

            return sb.ToString();
        }

        public static string Search(int key)
        {
            Hashtable table = CreateTable();
            return table.ContainsKey(key)
                ? $"Key {key} found → {table[key]}"
                : $"Key {key} not found";
        }
    }
}
