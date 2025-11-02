using Bridge;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bridge
{
    public enum Suit { club = 0, diamond, heart, spade }

    //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public class CCard
    {
        private char[] chars = { '2', '3', '4', '5', '6', '7', '8', '9', 'T', 'J', 'Q', 'K', 'A' };
        private Random random = new Random();
        private Suit _suit;
        private int _rank;
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        public CCard()
        {
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        public CCard(int suit, int rank)
        {
            _rank = rank;
            _suit = (Suit)suit;
        }
        public override string ToString() => "xx";
    }
    //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public class CDeck : List<CCard>
    {
        private int[] _deck;
        //================================================================
        public CDeck() { Initialize(); }
        //================================================================
        private void Initialize()
        {
            int i;
            _deck = new int[52];
            for (i = 0; i < _deck.Length; i++) _deck[i] = i;
            for (i = 0; i < 4; i++)
            {
                for (int j = 0; j < 13; j++)
                {
                    CCard card = new CCard(i, j);

                }
            }

        }
        public CCard Get(int ix)=> (ix < _deck.Length) ? this[_deck[ix]]:null;
    }
}
