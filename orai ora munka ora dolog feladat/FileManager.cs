using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace orai_ora_munka_ora_dolog_feladat
{
    public class FileManager
    {
        public static List<sebesseg> Readfile(string path)
        {
            try
            {
                int total = 0;
                List<sebesseg> utak = new List<sebesseg>();
                foreach (string line in File.ReadAllLines(path, Encoding.UTF8).Skip(1))
                {
                    string[] temp = line.Split(' ');
                    if(total == 0)
                    {
                        total = int.Parse(temp[0]);
                    }
                    else
                    {
                        utak.Add(new sebesseg(int.Parse(temp[0]), temp[1], total));
                    }
                }
                return utak;
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
        }
    }
}
