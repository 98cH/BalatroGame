using System.Collections.Generic;
using System.Linq;

namespace BalatroProject
{
    public class ThreeOfAKindCombination : ICombination
    {
        public bool IsMatch(List<CardBase> cards)
        {
            return cards.GroupBy(c => c.Value).Any(g => g.Count() >= 3);
        }

        public HandType GetHandType()
        {
            return HandType.ThreeOfAKind;
        }
    }
}