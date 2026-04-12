using System.Collections.Generic;
using System.Linq;

namespace BalatroProject
{
    public class CardEvaluator
    {
        public int GetCardScore(CardBase card, List<CardBase> allCards)
        {
            int score = card.GetScore();

            if (card is BonusCard)
                score += 10;

            if (card is ExtraCard extra)
            {
                int same = allCards.Count(c => c.Value == card.Value);
                score += (same - 1) * 2;
            }

            return score;
        }

        public int GetMultiplier(CardBase card)
        {
            if (card is GlassCard)
                return 2;

            return 1;
        }
    }
}