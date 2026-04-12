using System;
using System.Text;

namespace BalatroProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var deck = new Deck();
            deck.Shuffle();

            var hand = new PlayerHand(5);
            hand.DrawFromDeck(deck);

            var model = new Model(deck, hand);
            var viewModel = new ViewModel(model);

            viewModel.Run();
        }
    }
}