using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RobotArena
{
    internal class Robot : Ertekek
    {
        private const int HandSize = 5;
        private const int BaseEnergy = 3;
        public const int MinAttackCards = 4;

        private readonly Random random;
        private readonly List<Card> cards;
        private readonly List<Card> drawPile = new List<Card>();
        private readonly List<Card> hand = new List<Card>();
        private readonly List<Card> discardPile = new List<Card>();
        public IReadOnlyList<Part> Parts => parts;
        public int DamageBonus => parts.Sum(p => p.DamageBonus);

        public Robot(string playerName, int maxHp, IEnumerable<Card> deck, Random random)
            : base("RX-" + playerName, maxHp)
        {
            cards = deck.ToList();
            this.random = random;
        }

        private readonly List<Part> parts = new List<Part>();
        public int Energy { get; private set; }
        public int EnergyCap { get; private set; }
        public IReadOnlyList<Card> Cards => cards;
        public IReadOnlyList<Card> Hand => hand;
        public IReadOnlyList<Card> DrawPile => drawPile;
        public IReadOnlyList<Card> DiscardPile => discardPile;
        public int AttackCardCount => cards.Count(c => c.Type == CardType.Attack);

        public void StartMatch()
        {
            drawPile.Clear();
            hand.Clear();
            discardPile.Clear();
            drawPile.AddRange(cards);
            drawPile.Shuffle(random);
            ResetShield();
            Energy = 0;
        }

        public void StartTurn(bool firstTurnOfMatch)
        {
            ResetShield();
            EnergyCap = BaseEnergy;
            if (firstTurnOfMatch)
            {
                EnergyCap += parts.Sum(p => p.FirstTurnEnergy);
                AddShield(parts.Sum(p => p.StartShield));
            }
            Energy = EnergyCap;
            Draw(HandSize);
        }

        public int Draw(int count)
        {
            int drawn = 0;
            for (int i = 0; i < count; i++)
            {
                if (drawPile.Count == 0)
                {
                    if (discardPile.Count == 0) break;
                    drawPile.AddRange(discardPile);
                    discardPile.Clear();
                    drawPile.Shuffle(random);
                }
                Card card = drawPile[drawPile.Count - 1];
                drawPile.RemoveAt(drawPile.Count - 1);
                hand.Add(card);
                drawn++;
            }
            return drawn;
        }

        public bool CanPlay(int handIndex)
        {
            return handIndex >= 0 && handIndex < hand.Count && hand[handIndex].Cost <= Energy;
        }
        public string PlayCard(int handIndex, Enemy enemy)
        {
            if (handIndex < 0 || handIndex >= hand.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(handIndex));
            }
            Card card = hand[handIndex];
            if (card.Cost > Energy)
            {
                throw new InvalidOperationException("Nincs elég energia a lap kijátszásához.");
            }

            Energy -= card.Cost;
            hand.RemoveAt(handIndex);
            discardPile.Add(card);

            string message;
            switch (card.Type)
            {
                case CardType.Attack:
                    int damage = card.Value + DamageBonus;
                    enemy.TakeDamage(damage);
                    message = $"{Texts.AttackTexts.Pick(random)} {card.Name}: {damage} sebzés. {enemy.Name}: HP {enemy.Hp}/{enemy.MaxHp}";
                    break;
                case CardType.Shield:
                    AddShield(card.Value);
                    message = $"{Texts.BlockTexts.Pick(random)} {card.Name}: +{card.Value} pajzs. Pajzsod: {Shield}";
                    break;
                default:
                    int healed = Heal(card.Value);
                    message = $"{Texts.RepairTexts.Pick(random)} {card.Name}: +{healed} HP. HP: {Hp}/{MaxHp}";
                    break;
            }
            return message;
        }
        public void EndTurn()
        {
            discardPile.AddRange(hand);
            hand.Clear();
            Energy = 0;
        }

        public void AddCard(Card card)
        {
            cards.Add(card);
        }

        public bool CanRemoveCard(Card card)
        {
            return cards.Contains(card) && (card.Type != CardType.Attack || AttackCardCount > MinAttackCards);
        }

        public void RemoveCard(Card card)
        {
            if (!CanRemoveCard(card))
            {
                throw new InvalidOperationException("Nem lehet törolni ezt a lapot");
            }
            cards.Remove(card);
        }
        public void AddPart(Part part)
        {
            parts.Add(part);
            if (part.MaxHpBonus > 0)
            {
                IncreaseMaxHp(part.MaxHpBonus);
            }
        }
        
    }
}
