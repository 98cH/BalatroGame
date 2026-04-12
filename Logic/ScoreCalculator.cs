using System.Collections.Generic;

namespace BalatroProject
{
    public class ScoreCalculator
    {
        private CardEvaluator evaluator = new CardEvaluator();

        public int CalculateScore(List<CardBase> cards, HandType handType)
        {
            int baseScore = 0;
            int multiplier = 1;

            foreach (var card in cards)
            {
                baseScore += evaluator.GetCardScore(card, cards);
                multiplier *= evaluator.GetMultiplier(card);
            }

            int bonus = handType switch
            {
                HandType.HighCard => 0,
                HandType.Pair => 10,
                HandType.TwoPair => 20,
                HandType.ThreeOfAKind => 30,
                HandType.Flush => 50,
                _ => 0
            };

            return (baseScore + bonus) * multiplier;
        }
    }
}