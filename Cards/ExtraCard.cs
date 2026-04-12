namespace BalatroProject
{
    public class ExtraCard : CardBase
    {
        public ExtraCard(CardValue value, Suit suit) : base(value, suit)
        {
        }

        public override string GetDisplay()
        {
            return base.GetDisplay() + " (Extra)";
        }
    }
}