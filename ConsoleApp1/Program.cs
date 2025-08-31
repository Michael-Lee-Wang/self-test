namespace ConsoleApp1
{
    public enum Tx
    {
        None = 0,
        Tx1 = 1
    }

    public class xx2
    {
        public int ReadInt { get; set; }
        public string ReadText { get; set; }
        public void ConvertTo(xx2 xx, X x)
        {
            xx.ReadInt = x.ReadInt;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            var p = typeof(X).GetProperty("Tx");
            if (p.PropertyType.IsEnum) {
                Enum.TryParse(p.PropertyType, "1", true, out var tx);
            }
            var val = Convert.ChangeType("1", p.PropertyType);
            Console.WriteLine("Hello, World!");
            var x = new X();
            var xx2 = new xx2();
            xx2.ReadInt = x.ReadInt;
        }
    }

    public class X
    {
        public int ReadInt { get; set; }
        public string ReadText { get; set; }
        public Tx Tx { get; set; }
    }
}
