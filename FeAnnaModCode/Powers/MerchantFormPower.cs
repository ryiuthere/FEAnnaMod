using FeAnnaMod.FeAnnaModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Merchant Form (buff): at the start of the owner's turn, add this power's amount of Bullion to
/// hand. While active, the owner no longer gains Over-Encumbered (enforced in PocketChangePower).
/// </summary>
public class MerchantFormPower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // On apply, clear any Over-Encumbered the owner already has.
    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        var current = Owner.GetPowerAmount<OverEncumberedPower>();
        if (current > 0)
            await PowerCmd.Apply<OverEncumberedPower>(new ThrowingPlayerChoiceContext(), Owner, -current, Owner, null);

        await base.AfterApplied(applier, cardSource);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player && Amount > 0)
        {
            Flash();
            for (var i = 0; i < Amount; i++)
            {
                var bullion = CombatState.CreateCard<Bullion>(player);
                await CardPileCmd.AddGeneratedCardToCombat(bullion, PileType.Hand, player, CardPilePosition.Top);
            }
        }

        await base.AfterPlayerTurnStart(choiceContext, player);
    }
}
