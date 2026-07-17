using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Power. Whenever you spend or gain Pocket Change, deal 2 (3) damage to a random enemy.
/// </summary>
public class CoinToss() : FeAnnaModCard(1,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int DamageAmount = 2;
    private const int UpgradedDamageAmount = 3;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Damage", DamageAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PocketChangePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<CoinTossPower>(choiceContext, Owner.Creature, DynamicVars["Damage"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(UpgradedDamageAmount - DamageAmount);
    }
}
