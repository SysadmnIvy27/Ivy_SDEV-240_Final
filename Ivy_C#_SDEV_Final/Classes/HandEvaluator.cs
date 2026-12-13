
using System.Collections.Generic;
using System.Linq;

namespace Ivy_C__SDEV_Final.Classes
{
    public class HandResult
    {
        public int Category { get; set; }
        public int[] TieBreakers { get; set; }
        public string HandName { get; set; }
        public List<Card> BestFiveCards { get; set; }

        public int CompareTo(HandResult other)
        {
            if (Category != other.Category)
                return Category.CompareTo(other.Category);

            for (int i = 0; i < TieBreakers.Length; i++)
            {
                if (TieBreakers[i] != other.TieBreakers[i])
                    return TieBreakers[i].CompareTo(other.TieBreakers[i]);
            }

            return 0;
        }
    }

    public class HandEvaluator
    {
        public HandResult GetBestHand(List<Card> cards)
        {
            HandResult bestHand = null;

            FindCombinations(
                cards,
                new List<Card>(),
                0,
                ref bestHand);

            return bestHand;
        }

        private void FindCombinations(
            List<Card> cards,
            List<Card> selectedCards,
            int startIndex,
            ref HandResult bestHand)
        {
            if (selectedCards.Count == 5)
            {
                HandResult result = EvaluateFiveCards(selectedCards);

                if (bestHand == null ||
                    result.CompareTo(bestHand) > 0)
                {
                    bestHand = result;
                }

                return;
            }

            for (int i = startIndex;
                 i <= cards.Count - (5 - selectedCards.Count);
                 i++)
            {
                selectedCards.Add(cards[i]);

                FindCombinations(
                    cards,
                    selectedCards,
                    i + 1,
                    ref bestHand);

                selectedCards.RemoveAt(selectedCards.Count - 1);
            }
        }

        private HandResult EvaluateFiveCards(List<Card> cards)
        {
            var groups = cards
                .GroupBy(card => card.Value)
                .Select(group => new
                {
                    Value = group.Key,
                    Count = group.Count()
                })
                .OrderByDescending(group => group.Count)
                .ThenByDescending(group => group.Value)
                .ToList();

            bool isFlush = cards
                .All(card => card.Suit == cards[0].Suit);

            int straightHigh = GetStraightHigh(cards);

            bool isStraight = straightHigh > 0;

            int[] ranks = cards
                .Select(card => card.Value)
                .OrderByDescending(value => value)
                .ToArray();

            HandResult result = new HandResult
            {
                BestFiveCards = cards.ToList()
            };

            // Straight Flush
            if (isFlush && isStraight)
            {
                result.Category = 8;
                result.TieBreakers = new[] { straightHigh };

                result.HandName = straightHigh == 14
                    ? "Royal Flush"
                    : "Straight Flush";
            }

            // Four of a Kind
            else if (groups[0].Count == 4)
            {
                result.Category = 7;

                result.TieBreakers = new[]
                {
                    groups[0].Value,
                    groups[1].Value
                };

                result.HandName = "Four of a Kind";
            }

            // Full House
            else if (groups[0].Count == 3 &&
                     groups[1].Count == 2)
            {
                result.Category = 6;

                result.TieBreakers = new[]
                {
                    groups[0].Value,
                    groups[1].Value
                };

                result.HandName = "Full House";
            }

            // Flush
            else if (isFlush)
            {
                result.Category = 5;
                result.TieBreakers = ranks;
                result.HandName = "Flush";
            }

            // Straight
            else if (isStraight)
            {
                result.Category = 4;
                result.TieBreakers = new[] { straightHigh };
                result.HandName = "Straight";
            }

            // Three of a Kind
            else if (groups[0].Count == 3)
            {
                result.Category = 3;

                result.TieBreakers = new[]
                {
                    groups[0].Value,
                    groups[1].Value,
                    groups[2].Value
                };

                result.HandName = "Three of a Kind";
            }

            // Two Pair
            else if (groups[0].Count == 2 &&
                     groups[1].Count == 2)
            {
                result.Category = 2;

                result.TieBreakers = new[]
                {
                    groups[0].Value,
                    groups[1].Value,
                    groups[2].Value
                };

                result.HandName = "Two Pair";
            }

            // One Pair
            else if (groups[0].Count == 2)
            {
                result.Category = 1;

                result.TieBreakers = new[]
                {
                    groups[0].Value,
                    groups[1].Value,
                    groups[2].Value,
                    groups[3].Value
                };

                result.HandName = "One Pair";
            }

            // High Card
            else
            {
                result.Category = 0;
                result.TieBreakers = ranks;
                result.HandName = "High Card";
            }

            return result;
        }

        private int GetStraightHigh(List<Card> cards)
        {
            List<int> values = cards
                .Select(card => card.Value)
                .Distinct()
                .OrderByDescending(value => value)
                .ToList();

            // An ace can also count as a 1 in A-2-3-4-5.
            if (values.Contains(14))
                values.Add(1);

            for (int i = 0; i <= values.Count - 5; i++)
            {
                bool isStraight = true;

                for (int j = 0; j < 4; j++)
                {
                    if (values[i + j] - 1 != values[i + j + 1])
                    {
                        isStraight = false;
                        break;
                    }
                }

                if (isStraight)
                    return values[i] == 1 ? 5 : values[i];
            }

            return 0;
        }
    }
}
