using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// If the target intends to attack, apply 1 (2) Vulnerable.
/// </summary>
public class CheapShot() : FeAnnaModCard(0,
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy)
{
    private const int VulnerableAmount = 1;
    private const int UpgradedVulnerableAmount = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Vulnerable", VulnerableAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target is null)
        {
            return;
        }

        if (play.Target.Monster?.IntendsToAttack ?? false)
            await PowerCmd.Apply<VulnerablePower>(choiceContext, play.Target, DynamicVars["Vulnerable"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Vulnerable"].UpgradeValueBy(UpgradedVulnerableAmount - VulnerableAmount);
    }
}
