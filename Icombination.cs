using System.Collections.Generic;

namespace BalatroProject
{
    public interface ICombination
    {
        bool IsMatch(List<CardBase> cards);
        HandType GetHandType();
    }
}