namespace BalatroProject
{
    public class BonusCard : CardBase
    {
        public BonusCard(CardValue value, Suit suit) : base(value, suit)
        {
        }

        public override string GetDisplay()
        {
            return base.GetDisplay() + " (Bonus)";
        }
    }
}