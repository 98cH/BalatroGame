using System.Collections.Generic;

namespace BalatroProject
{
    public class HandEvaluator
    {
        private List<ICombination> combinations;

        public HandEvaluator()
        {
            combinations = new List<ICombination>
            {
                new FlushCombination(),
                new ThreeOfAKindCombination(),
                new PairCombination(),
                new HighCardCombination()
            };
        }

        public (HandType handType, List<CardBase> usedCards) Evaluate(List<CardBase> cards)
        {
            foreach (var combo in combinations)
            {
                if (combo.IsMatch(cards))
                {
                    return (combo.GetHandType(), cards);
                }
            }

            return (HandType.None, cards);
        }
    }
}