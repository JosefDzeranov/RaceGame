using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Race
{
    public static class FileSystem
    {

        public static void Replace(string path, string data)
        {
            var writer = new StreamWriter(path, false);
            writer.WriteLine(data);
            writer.Close();
        }


        public static string GetData(string path)
        {
            var data = string.Empty;
            using (StreamReader sr = new StreamReader(path))
            {
                data = sr.ReadToEnd();
            }
            return data;
        }

        public static bool Exists(string path)
        {
            return File.Exists(path);
        }

        public static void Delete(string path)
        {
            File.Delete(path);
        }
    }
}
