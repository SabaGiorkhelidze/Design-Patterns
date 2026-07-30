using DesignPatterns.Patterns.SOLID.Single_Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.SOLID.Single_Repository
{
    public class Persistence
    {
        public void Save(Journal journal, string filename)
        {
            File.WriteAllText(filename, journal.ToString());
        }

        public static Journal Load(string filename)
        {
            throw new NotImplementedException();
        }

        public static Journal Load(Uri uri)
        {
            throw new NotImplementedException();
        }
    }
}
