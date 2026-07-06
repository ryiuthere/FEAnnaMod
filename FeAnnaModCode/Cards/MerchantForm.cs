using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Power. At the start of your turn, gain 2 (3) Bullion.
/// </summary>
public class MerchantForm() : FeAnnaModCard(3,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    private const int BullionAmount = 2;
    private const int UpgradedBullionAmount = 3;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Bullion", BullionAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Bullion>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<MerchantFormPower>(choiceContext, Owner.Creature, DynamicVars["Bullion"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Bullion"].UpgradeValueBy(UpgradedBullionAmount - BullionAmount);
    }
}
