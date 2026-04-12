using System.Collections.Generic;

namespace BalatroProject
{
    public class HighCardCombination : ICombination
    {
        public bool IsMatch(List<CardBase> cards)
        {
            return true;
        }

        public HandType GetHandType()
        {
            return HandType.HighCard;
        }
    }
}