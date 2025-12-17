using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estructuras
{
    class Dictionary
    {
        public static string Show()
        {
            var dict = new Dictionary<int, string>
            {
                {1,"One"},
                {2,"Two"},
                {3,"Three"}
            };

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Dictionary:");
            sb.AppendLine("-----------");
            foreach (var item in dict)
                sb.AppendLine(item.Key + " -> " + item.Value);

            return sb.ToString();
        }
    }
}
