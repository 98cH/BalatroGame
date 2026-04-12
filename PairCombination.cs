using System.Collections.Generic;
using System.Linq;

namespace BalatroProject
{
    public class PairCombination : ICombination
    {
        public bool IsMatch(List<CardBase> cards)
        {
            return cards.GroupBy(c => c.Value).Any(g => g.Count() >= 2);
        }

        public HandType GetHandType()
        {
            return HandType.Pair;
        }
    }
}