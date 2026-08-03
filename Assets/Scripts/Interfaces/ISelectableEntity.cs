using UnityEngine;

public interface ISelectableEntity : IDamageable, ISelectable
{
    Sprite Icon { get; }
    string DisplayName { get; }
    Bounds WorldBounds { get; }
    Faction Faction { get; }
}
