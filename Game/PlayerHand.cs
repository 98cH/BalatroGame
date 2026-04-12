using System.Collections.Generic;

namespace BalatroProject
{
    public class PlayerHand
    {
        private List<Card> hand = new List<Card>();
        private List<int> selectedIndexes = new List<int>();

        public int MaxCards { get; }

        public PlayerHand(int maxCards)
        {
            MaxCards = maxCards;
        }

        public List<Card> CardsInHand => hand;

        public void DrawFromDeck(Deck deck)
        {
            hand.Clear();
            selectedIndexes.Clear();

            for (int i = 0; i < MaxCards; i++)
            {
                var card = deck.TakeCard();
                if (card != null)
                    hand.Add(card);
            }
        }

        public void DrawHand(Deck deck)
        {
            DrawFromDeck(deck);
        }

        public void SelectCard(int index)
        {
            if (index < 0 || index >= hand.Count)
                return;

            if (selectedIndexes.Contains(index))
                selectedIndexes.Remove(index);
            else
                selectedIndexes.Add(index);
        }

        public void DeselectCard(int index)
        {
            if (selectedIndexes.Contains(index))
                selectedIndexes.Remove(index);
        }

        public bool IsSelected(int index)
        {
            return selectedIndexes.Contains(index);
        }

        public List<Card> GetSelectedCards()
        {
            var selected = new List<Card>();

            foreach (var i in selectedIndexes)
                selected.Add(hand[i]);

            return selected;
        }

        public void RemoveSelected()
        {
            selectedIndexes.Sort();
            selectedIndexes.Reverse();

            foreach (var i in selectedIndexes)
                hand.RemoveAt(i);

            selectedIndexes.Clear();
        }

        public void ClearSelection()
        {
            selectedIndexes.Clear();
        }
    }
}