# To finish with the decompiler

Two fixes are **not done yet** because they need game API details from `sts2.dll`:
Armory's X cost and Cold Hard Cash. Everything marked "Unverified" below is a best guess.
Delete this file when both are finished.

Do not commit `sts2.dll` or decompiled game source; this repo is public.

## 1. Look these up

In Rider: open `sts2` under Dependencies, or press Ctrl+N / double Shift and tick "include
non-project items". ILSpy also works on `<game folder>/data_sts2_windows_x86_64/sts2.dll`.

| Look at | What to find out |
|---|---|
| `Whirlwind` (or any X-cost card) | Its constructor cost, how it declares X cost, how `OnPlay` reads X |
| `CardModel` | The X-cost member's exact name and access; whether cost `-1` means unplayable |
| `CardEnergyCost` | What sets `CostsX`; what `AddUntilPlayed` does to an X-cost card |
| `AbstractModel` | Exact signatures of `ShouldPlay`, `BeforeCardPlayed`, or the closest equivalents |
| `CardModel.CanPlay` and the manual play path | Order of: playability check, energy payment, `AfterEnergySpent`, `BeforeCardPlayed`, `OnPlay` |
| `CardPlay` | How replays and auto-plays are marked; whether `BeforeCardPlayed` / `AfterCardPlayed` run once per replay |

## 2. Armory (`FeAnnaModCode/Cards/Armory.cs`)

**Problem:** it passes `-1` as its cost. I believe X-cost cards instead use a normal cost of 0 plus a
separate override, and that a negative cost means unplayable.

**Unverified fix:**

```csharp
public class Armory() : FeAnnaModCard(0, ...)   // was -1
{
    protected override bool HasEnergyCostX => true;
```

- Keep the rule that it is unplayable when Pocket Change is less than current Energy.
- Compare how `Whirlwind` reads X with Armory's `play.Resources.EnergySpent`. If the game has a
  helper for X (so effects that raise X work), use it for the Block count.
- `NextCardDiscountPower` already skips cards with `CostsX`, so it needs no change.

**Test:** 3 Energy and 3 Pocket Change gives 8 Block three times. 3 Energy and 2 Pocket Change is
unplayable. The card shows X as its cost.

## 3. Cold Hard Cash (`FeAnnaModCode/Powers/ColdHardCashPower.cs`)

**Problem:** `TryModifyEnergyCostInCombat` remembers a debt in `_pendingCost` when a card looks
affordable, but doesn't clear it if the card stops being affordable. The card then costs Energy *and*
Pocket Change. **This bug is still in the code.**

**Agreed behaviour, for the turn it is played:**

- Cards cost Pocket Change instead of Energy.
- Cards you can't afford in Pocket Change are unplayable, even if you have the Energy.
- Cards that also Spend need both amounts. Invest (cost 2, Spend 3) needs 5.
- For X-cost cards, X is your current Energy, but you pay X Pocket Change and keep the Energy.
- Armory therefore costs double: X for its cost plus X for its Spend. With 3 Energy it needs 6.

**Planned approach:**

1. In `TryModifyEnergyCostInCombat`, always set the owner's non-X cards to 0 Energy and record the
   original price. Drop the affordability check, and overwrite the recorded price every time.
2. Block unaffordable cards with the `ShouldPlay` hook. The amount needed is the price plus the
   card's own Spend. All fixed-Spend cards have a `"Spend"` dynamic var, so
   `card.DynamicVars.ContainsKey("Spend")` finds it. Armory has no such var and needs its own case (2X in total).
3. Take the payment before the card's effect (`BeforeCardPlayed`), once per card, not per replay.
   Spear and Liquidate then use what is left. Keep adding one `SpendTrackerPower` per payment.
4. For X-cost cards: X = current Energy, price = X Pocket Change, Energy is kept. Check in the
   play path whether X can be captured without the Energy being removed.
5. Update the text in `cards.json` and `powers.json` to say unaffordable cards can't be played.

Unverified hook shapes:

```csharp
public override bool ShouldPlay(CardModel card, AutoPlayType autoPlayType)
public override Task BeforeCardPlayed(CardPlay cardPlay)
```

**Watch for:**

- Auto-played cards are normally free, so they probably shouldn't be charged or blocked.
- With Buy Gifts active, the order the two powers modify the cost decides whether the recorded price
  includes the discount. It should.
- The cost query can run at any time (e.g. for display), so nothing should be charged from it.

**Test:** with 3 Pocket Change and two 2-cost cards, playing the first leaves 1 and makes the second
unplayable, with no Energy spent. Next turn everything costs Energy again.
With 3 Energy, Armory is unplayable at 5 Pocket Change; at 6 it gives Block 3 times, leaves 0 Pocket
Change and keeps all 3 Energy.

## 4. Playtest the changes already made

None of these have been compiled against the game or played.

- **Unsheath:** take unblocked attack damage on the enemy turn; Vantage stays. It can be lost again
  the turn after.
- **Bigger Purse:** two copies draw on the first 2 Spends each turn (base + upgraded: 3). With
  Shopping Spree, the start-of-turn Spend counts towards the new turn whichever was played first.
- **Capital Gains:** draw a card from Plan, hold it until a later turn, then play it: gain 1. Playing
  it again later without Planning it gives nothing. Also try a card from outside this mod.
  With Replay, only the first play should pay, as that is the one that uses the discount.
- **Plan X:** Plan a card from hand: it shows "Plan 1", the tooltip, and the lower cost, in the Plan pile
  and in hand. Plan it again unplayed: "Plan 2", costs 2 less. Play it: the line and discount go.
  Play Careful Strike: it shows "Plan 1" in the Plan pile and is discounted when drawn. Also try a
  card from outside this mod, and check the "Plan 1" line sits well next to Exhaust/Retain.
- **Rarity:** Lancefaire and Capital Gains show as Uncommon.
- **Startup:** no missing-keyword errors now that Spendthrift is gone.
