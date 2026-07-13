using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Relics;

/// <summary>
/// Wallet (starting relic): at the start of combat, lose 2 Gold and gain 2 Pocket Change.
/// </summary>
public class WalletRelic : FeAnnaModRelic
{
    private const int GoldAmount = 2;
    private const int PocketChangeAmount = 2;

    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new GoldVar(GoldAmount), new IntVar("PocketChange", PocketChangeAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PocketChangePower>(), HoverTipFactory.FromPower<OverEncumberedPower>()];

    public override async Task BeforeCombatStart()
    {
        Flash();
        await PlayerCmd.LoseGold(2, Owner);
        await PowerCmd.Apply<PocketChangePower>(new ThrowingPlayerChoiceContext(), Owner.Creature, 2, null, null);
    }
}
