using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Relics;

/// <summary>
/// Wallet (starting relic): whenever you spend Energy, gain that much Pocket Change.
/// </summary>
public class WalletRelic : FeAnnaModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PocketChangePower>()];

    public override async Task AfterEnergySpent(CardModel card, int amount)
    {
        if (amount > 0 && card.Owner == Owner)
        {
            Flash();
            await PowerCmd.Apply<PocketChangePower>(new ThrowingPlayerChoiceContext(), Owner.Creature, amount, null, null);
        }

        await base.AfterEnergySpent(card, amount);
    }
}
