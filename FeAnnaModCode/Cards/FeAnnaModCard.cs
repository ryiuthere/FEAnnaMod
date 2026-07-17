using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using FeAnnaMod.FeAnnaModCode.Character;
using FeAnnaMod.FeAnnaModCode.Extensions;
using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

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

    /// <summary>Spend X: lose X Pocket Change, and record one Spend event for this turn.</summary>
    protected async Task Spend(PlayerChoiceContext choiceContext, decimal x)
    {
        await PowerCmd.Apply<PocketChangePower>(choiceContext, Owner.Creature, -x, Owner.Creature, this);
        if (x > 0)
            await PowerCmd.Apply<SpendTrackerPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    /// <summary>Number of times the owner has spent Pocket Change this turn (one per Spend event). 0 outside combat.</summary>
    protected int SpendsThisTurn =>
        CombatState is null ? 0 : Owner.Creature.GetPowerAmount<SpendTrackerPower>();

    /// <summary>
    /// Plan: move <paramref name="card"/> to the bottom of the owner's Plan pile. Ensures PlanPower
    /// is active so the card is drawn back (cost reduced by 1 until played) at the start of a turn.
    /// </summary>
    protected Task Plan(PlayerChoiceContext choiceContext, CardModel card) =>
        CombatState is null ? Task.CompletedTask : PlanForPlayer(choiceContext, Owner, card, this);

    /// <summary>
    /// Plan <paramref name="card"/> (which must belong to <paramref name="player"/>) onto the bottom
    /// of that player's Plan pile. Ensures their PlanPower is active and fires the planned trigger.
    /// Used both for the caster (via <see cref="Plan"/>) and for allies (e.g. Profit Share).
    /// </summary>
    public static async Task PlanForPlayer(PlayerChoiceContext choiceContext, Player player, CardModel card, CardModel? source)
    {
        if (!player.Creature.HasPower<PlanPower>())
            await PowerCmd.Apply<PlanPower>(choiceContext, player.Creature, 1, player.Creature, source);

        // Only a discard-pile source needs Add's move animation skipped (it otherwise flies off to a
        // default top-left anchor); PreviewCardPileAdd then does the single "show at center, then
        // settle into the Plan pile" flourish. For a hand source, keep the normal move -- skipping it
        // there leaves a ghost copy of the card in hand until the next action.
        var fromDiscard = PileType.Discard.GetPile(player)?.Cards.Contains(card) ?? false;
        var result = await CardPileCmd.Add(card, PlanPile.Plan, CardPilePosition.Bottom, source, skipVisuals: fromDiscard);
        CardCmd.PreviewCardPileAdd(result);

        await NotifyPlanned(choiceContext, player.Creature);
    }

    /// <summary>
    /// Plan a freshly generated card (one not yet in any pile) onto the bottom of the Plan pile,
    /// with the same center preview and PlanPower activation as <see cref="Plan"/>.
    /// </summary>
    protected async Task PlanGenerated(PlayerChoiceContext choiceContext, CardModel card)
    {
        if (CombatState is null)
            return;

        if (!Owner.Creature.HasPower<PlanPower>())
            await PowerCmd.Apply<PlanPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);

        var result = await CardPileCmd.AddGeneratedCardToCombat(card, PlanPile.Plan, Owner, CardPilePosition.Bottom);
        CardCmd.PreviewCardPileAdd(result);

        await NotifyPlanned(choiceContext, Owner.Creature);
    }

    /// <summary>
    /// Fire the "a card was Planned" trigger for the owner. Currently: Keikaku grants Vantage. Called
    /// from every place a card enters the Plan pile (<see cref="Plan"/>, <see cref="PlanGenerated"/>,
    /// Feint's self-route, and PlanNextAttackPower's play routing).
    /// </summary>
    public static async Task NotifyPlanned(PlayerChoiceContext choiceContext, Creature owner)
    {
        var keikaku = owner.GetPowerAmount<KeikakuPower>();
        if (keikaku > 0)
            await PowerCmd.Apply<VantagePower>(choiceContext, owner, keikaku, owner, null);
    }

    /// <summary>
    /// Draw up to <paramref name="count"/> cards from the top of the owner's Plan pile into hand,
    /// each with its cost reduced by 1 until played, firing <see cref="OnDrawnFromPlan"/> per card.
    /// </summary>
    protected async Task DrawPlanned(PlayerChoiceContext choiceContext, int count)
    {
        if (CombatState is null || count <= 0)
            return;

        if (CardPile.Get(PlanPile.Plan, Owner) is not { } plan)
            return;

        // Snapshot the top cards before moving them (moving mutates the pile).
        foreach (var card in plan.Cards.Take(count).ToList())
            await PullFromPlan(choiceContext, card);
    }

    /// <summary>
    /// Move a single card out of the Plan pile into hand (cost -1 until played) and fire its
    /// <see cref="OnDrawnFromPlan"/> hook. Shared by cards and by PlanPower's turn-start draw.
    /// </summary>
    public static async Task PullFromPlan(PlayerChoiceContext choiceContext, CardModel card)
    {
        await CardPileCmd.Add(card, PileType.Hand, CardPilePosition.Bottom);
        card.EnergyCost.AddUntilPlayed(-1);

        if (card is FeAnnaModCard planned)
        {
            planned._planPullRound = planned.CombatState?.RoundNumber ?? -1;
            await planned.OnDrawnFromPlan(choiceContext);
        }
    }

    // RoundNumber this card was last pulled out of the Plan pile; -1 if never. Player acts once per
    // round, so "same round" == "this turn", and it can't leak across turns if the card is pulled,
    // left unplayed, then re-drawn normally next turn.
    private int _planPullRound = -1;

    /// <summary>True if this card was drawn out of the Plan pile during the current turn.</summary>
    public bool WasPlannedThisTurn => CombatState is not null && _planPullRound == CombatState.RoundNumber;

    /// <summary>
    /// Called when this card is drawn out of the Plan pile (by PlanPower or an effect). Default: nothing.
    /// </summary>
    public virtual Task OnDrawnFromPlan(PlayerChoiceContext choiceContext) => Task.CompletedTask;
}