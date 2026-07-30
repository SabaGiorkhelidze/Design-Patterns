using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.SOLID.Single_Repository
{
    public class Journal
    {
        private readonly List<String> entries = new List<string>();
        private static int count = 0;

        public int addEntries(string text)
        {
            entries.Add($"{count++}: {text}");
            return count;
        }
        public void removeEntrie(int index)
        {
            entries.RemoveAt(index);
        }

        public override string ToString()
        {
            return String.Join(Environment.NewLine, entries);
        }

        
    }
}
