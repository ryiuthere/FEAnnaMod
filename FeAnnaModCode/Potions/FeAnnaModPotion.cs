using BaseLib.Abstracts;
using BaseLib.Utils;
using FeAnnaMod.FeAnnaModCode.Character;

namespace FeAnnaMod.FeAnnaModCode.Potions;

[Pool(typeof(FeAnnaModPotionPool))]
public abstract class FeAnnaModPotion : CustomPotionModel;