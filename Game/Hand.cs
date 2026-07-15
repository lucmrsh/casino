using System.Collections.Generic;
using System.Linq;

namespace Casino.Game
{
    public class Hand
    {
        private readonly List<Card> _cards = new();

        public IReadOnlyList<Card> Cards => _cards;

        public void Add(Card c) => _cards.Add(c);

        public int BestValue()
        {
            int total = _cards.Sum(c => c.Value);
            int aces = _cards.Count(c => c.Rank == 1);

            while (total > 21 && aces > 0)
            {
                total -= 10; // count an Ace as 1 instead of 11
                aces--;
            }

            return total;
        }

        public bool IsBust() => BestValue() > 21;

        public void Clear() => _cards.Clear();
    }
}
