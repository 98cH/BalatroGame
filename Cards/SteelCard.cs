namespace BalatroProject
{
    public class SteelCard : CardBase
    {
        public SteelCard(CardValue value, Suit suit) : base(value, suit)
        {
        }

        public override string GetDisplay()
        {
            return base.GetDisplay() + " (Steel)";
        }
    }
}