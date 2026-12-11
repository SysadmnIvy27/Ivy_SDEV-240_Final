namespace Ivy_C__SDEV_Final.Classes
{
    public class Card
    {
        public int Value { get; set; }
        public string Display { get; set; }
        public string Suit { get; set; }

        public Card(int value, string display, string suit)
        {
            Value = value;
            Display = display;
            Suit = suit;
        }

        public override string ToString()
        {
            return Display;
        }
    }
}