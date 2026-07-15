using System;
using System.Collections.Generic;

namespace Casino.Game
{
    public class Deck
    {
        private readonly List<Card> _cards = new();
        private readonly Random _rnd = new();

        public Deck()
        {
            Reset();
        }

        public void Reset()
        {
            _cards.Clear();
            foreach (Suit s in Enum.GetValues(typeof(Suit)))
            {
                for (int r = 1; r <= 13; r++)
                {
                    _cards.Add(new Card(s, r));
                }
            }
        }

        public void Shuffle()
        {
            for (int i = _cards.Count - 1; i > 0; i--)
            {
                int j = _rnd.Next(i + 1);
                var tmp = _cards[i];
                _cards[i] = _cards[j];
                _cards[j] = tmp;
            }
        }

        public Card Draw()
        {
            if (_cards.Count == 0) throw new InvalidOperationException("Deck empty");
            var c = _cards[0];
            _cards.RemoveAt(0);
            return c;
        }
    }
}
