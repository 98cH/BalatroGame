namespace BalatroProject
{
    public abstract class CardBase : ICard
    {
        public CardValue Value { get; protected set; }
        public Suit Suit { get; protected set; }

        public CardBase(CardValue value, Suit suit)
        {
            Value = value;
            Suit = suit;
        }

        public virtual int GetScore()
        {
            return (int)Value;
        }

        public virtual string GetDisplay()
        {
            string value = Value switch
            {
                CardValue.Ace => "A",
                CardValue.King => "K",
                CardValue.Queen => "Q",
                CardValue.Jack => "J",
                _ => ((int)Value).ToString()
            };

            string suit = Suit switch
            {
                Suit.Hearts => "♥",
                Suit.Diamonds => "♦",
                Suit.Clubs => "♣",
                Suit.Spades => "♠",
                _ => ""
            };

            return $"{value}{suit}";
        }
    }
}