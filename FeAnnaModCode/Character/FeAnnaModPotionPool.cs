using BaseLib.Abstracts;
using FeAnnaMod.FeAnnaModCode.Extensions;
using Godot;

namespace FeAnnaMod.FeAnnaModCode.Character;

public class FeAnnaModPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => FeAnnaMod.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}