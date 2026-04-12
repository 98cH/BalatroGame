using System.Collections.Generic;
using System.Linq;

namespace BalatroProject
{
    public class GameEngine
    {
        private Model model;
        private HandEvaluator evaluator = new HandEvaluator();
        private ScoreCalculator calculator = new ScoreCalculator();

        public int TotalScore { get; private set; }
        public int Rounds { get; private set; }
        public int MaxRounds { get; private set; } = 5;

        public GameEngine(Model model)
        {
            this.model = model;
            TotalScore = 0;
            Rounds = 0;
        }

        public void StartGame()
        {
            model.Deck.Reset();
            model.Deck.Shuffle();

            model.PlayerHand = new PlayerHand(5);
            model.PlayerHand.DrawFromDeck(model.Deck);
        }

        public (int score, HandType handType) PlayRound()
        {
            List<CardBase> selected = model.PlayerHand.GetSelected();
            var allCards = model.PlayerHand.CardsInHand.Cast<CardBase>().ToList();

            if (selected.Count == 0)
                return (0, HandType.None);

            var result = evaluator.Evaluate(selected);

            int score = calculator.CalculateScore(selected, result.handType);

            double steelMultiplier = 1.0;

            foreach (var card in allCards)
            {
                if (!selected.Contains(card) && card is SteelCard)
                {
                    steelMultiplier *= 1.5;
                }
            }

            score = (int)(score * steelMultiplier);

            TotalScore += score;
            Rounds++;

            model.PlayerHand.RemoveSelected();
            model.PlayerHand.DrawFromDeck(model.Deck);

            return (score, result.handType);
        }

        public bool IsGameOver()
        {
            return Rounds >= MaxRounds;
        }

        public void Reset()
        {
            TotalScore = 0;
            Rounds = 0;

            StartGame();
        }

        public Model GetModel()
        {
            return model;
        }
    }
}