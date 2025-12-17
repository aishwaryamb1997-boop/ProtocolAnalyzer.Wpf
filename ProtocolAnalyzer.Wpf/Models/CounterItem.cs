namespace ProtocolAnalyzer.Wpf.Models
{
    public class CounterItem
    {
        public string Name { get; }
        public int Value { get; }

        public CounterItem(string name, int value)
        {
            Name = name;
            Value = value;
        }
    }
}
