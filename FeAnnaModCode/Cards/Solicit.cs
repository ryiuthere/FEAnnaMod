using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Gain 2 Pocket Change, then permanently increase that amount by 1 (2 when upgraded). The increase
/// persists across combats (stored on the deck version, like Genetic Algorithm).
/// </summary>
public sealed class Solicit() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    private const int BaseGain = 2;

    private int _currentGain = BaseGain;
    private int _increasedGain;

    [SavedProperty]
    public int CurrentGain
    {
        get => _currentGain;
        set
        {
            AssertMutable();
            _currentGain = value;
            DynamicVars["PocketChange"].BaseValue = _currentGain;
        }
    }

    [SavedProperty]
    public int IncreasedGain
    {
        get => _increasedGain;
        set
        {
            AssertMutable();
            _increasedGain = value;
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("PocketChange", CurrentGain), new IntVar("Increase", 1)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Sell(choiceContext, DynamicVars["PocketChange"].BaseValue);

        var increase = DynamicVars["Increase"].IntValue;
        BuffFromPlay(increase);
        (DeckVersion as Solicit)?.BuffFromPlay(increase);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Increase"].UpgradeValueBy(1);
    }

    private void BuffFromPlay(int extra)
    {
        IncreasedGain += extra;
        CurrentGain = BaseGain + IncreasedGain;
    }
}
