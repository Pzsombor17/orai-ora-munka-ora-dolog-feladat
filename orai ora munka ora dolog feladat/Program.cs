namespace orai_ora_munka_ora_dolog_feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<sebesseg> utak = FileManager.Readfile("ut.csv");
            foreach (sebesseg item in utak)
            {
                Console.WriteLine(item);
            }
        }
    }
}
