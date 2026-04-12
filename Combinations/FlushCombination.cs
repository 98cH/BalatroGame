using System.Collections.Generic;
using System.Linq;

namespace BalatroProject
{
    public class FlushCombination : ICombination
    {
        public bool IsMatch(List<CardBase> cards)
        {
            return cards
                .Where(c => c.Suit != Suit.None)
                .GroupBy(c => c.Suit)
                .Any(g => g.Count() >= 5);
        }

        public HandType GetHandType()
        {
            return HandType.Flush;
        }
    }
}