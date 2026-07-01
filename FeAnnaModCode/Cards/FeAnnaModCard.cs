using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using FeAnnaMod.FeAnnaModCode.Character;
using FeAnnaMod.FeAnnaModCode.Extensions;
using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// This is the base class for your mod's cards, which is set up to load the card's images from your mod's resources.
/// When creating a card, right click the Cards folder and create a new file with the Custom Card template.
/// This will generate a class that extends this one.
/// You can also just create the class manually; just make sure to inherit from this class.
/// </summary>
[Pool(typeof(FeAnnaModCardPool))]
public abstract class FeAnnaModCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    CustomCardModel(cost, type, rarity, target)
{
    //Image size:
    //Normal art: 1000x760 (Using 500x380 should also work, it will simply be scaled.)
    //Full art: 606x852
    public override string CustomPortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();

    //Smaller variants of card images for efficiency:
    //Smaller variant of fullart: 250x350
    //Smaller variant of normalart: 250x190

    //Uses card_portraits/card_name.png as image path. These should be smaller images.
    public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();

    /// <summary>Number of Bullion currently in the owner's hand. 0 outside combat.</summary>
    // Bullion lives in hand (generated there + Retain). Swap to Owner.Piles.SelectMany(p => p.Cards)
    // if Spendthrift should count Bullion across all piles instead of just hand.
    protected int BullionInHand =>
        CombatState is null ? 0 : PileType.Hand.GetPile(Owner).Cards.Count(c => c is Bullion);

    /// <summary>Spendthrift X: true if the owner currently has at least <paramref name="x"/> Bullion.</summary>
    protected bool HasSpendthrift(int x) => BullionInHand >= x;

    /// <summary>Sell X: gain X Pocket Change.</summary>
    protected Task Sell(PlayerChoiceContext choiceContext, decimal x) =>
        PowerCmd.Apply<PocketChangePower>(choiceContext, Owner.Creature, x, Owner.Creature, this);

    /// <summary>Pocket Change the owner currently has. 0 outside combat.</summary>
    protected int PocketChange =>
        CombatState is null ? 0 : Owner.Creature.GetPowerAmount<PocketChangePower>();

    /// <summary>Spend X: true if the owner has at least <paramref name="x"/> Pocket Change to spend.</summary>
    protected bool CanSpend(int x) => PocketChange >= x;

    /// <summary>Spend X: lose X Pocket Change.</summary>
    protected Task Spend(PlayerChoiceContext choiceContext, decimal x) =>
        PowerCmd.Apply<PocketChangePower>(choiceContext, Owner.Creature, -x, Owner.Creature, this);
}