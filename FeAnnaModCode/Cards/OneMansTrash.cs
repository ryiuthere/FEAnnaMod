using System.Linq;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Add a random Common card from this character's pool to your hand. That card gains Replay 1
/// (Replay 2 when this is upgraded). Exhaust.
/// </summary>
public class OneMansTrash() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.None)
{
    private const int ReplayAmount = 1;
    private const int UpgradedReplayAmount = 2;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.ReplayStatic)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        var commons = ModelDb.AllCards
            .Where(c => c.Rarity == CardRarity.Common && 
                        c.Pool == Owner.Character.CardPool &&
                        c.CanBeGeneratedInCombat)
            .ToList();
        if (commons.Count == 0)
        {
            return;
        }

        var picked = Owner.RunState.Rng.CombatCardGeneration.NextItem(commons);
        if (picked != null)
        {
            var card = CombatState.CreateCard(picked, Owner);
            card.BaseReplayCount += IsUpgraded ? UpgradedReplayAmount : ReplayAmount;

            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner, CardPilePosition.Top);
        }
    }
}
