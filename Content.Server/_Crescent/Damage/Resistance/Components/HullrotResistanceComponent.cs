namespace Content.Server._Crescent.Damage.Resistance.Components;


[RegisterComponent]
public sealed partial class HullrotResistanceComponent : Component
{
    [DataField("rotprotected")]
    public bool RotProtected = true;

    [DataField("resistance")]
    public float HullrotResistance = 1f;
}
