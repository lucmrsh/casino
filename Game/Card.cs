using System;

namespace Casino.Game
{
    public enum Suit { Clubs, Diamonds, Hearts, Spades }

    //Testkommentar
    public class Card
    {
        public Suit Suit { get; }
        public int Rank { get; } // 1..13 (1=Ace, 11=J,12=Q,13=K)

        public Card(Suit suit, int rank)
        {
            Suit = suit;
            Rank = rank;
        }

        public int Value
        {
            get
            {
                if (Rank >= 10) return 10;
                if (Rank == 1) return 11; // Ace as 11 by default
                return Rank;
            }
        }

        public string RankString
        {
            get
            {
                return Rank switch
                {
                    1 => "A",
                    11 => "J",
                    12 => "Q",
                    13 => "K",
                    _ => Rank.ToString()
                };
            }
        }

        public string SuitString
        {
            get
            {
                return Suit switch
                {
                    Suit.Clubs => "♣",
                    Suit.Diamonds => "♦",
                    Suit.Hearts => "♥",
                    Suit.Spades => "♠",
                    _ => "?"
                };
            }
        }

        public override string ToString() => $"{RankString}{SuitString}";
    }
}
