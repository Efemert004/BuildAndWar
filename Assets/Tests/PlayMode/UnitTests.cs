using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class UnitTests
{
    private static void SetPrivateField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
        field.SetValue(target, value);
    }

    // Regression test for a real bug: Unit.Initialize used to overwrite the prefab-authored
    // collider size with spriteRenderer.sprite.bounds.size. That size is the sprite's alpha-trimmed
    // native content bounds, not the padded canvas - after the unit's VisualScale transform multiply
    // it produced a collider several grid cells wide instead of the intended ~1 cell, so a soldier
    // standing right next to a building could be physically shoved/wedged by its own oversized
    // hitbox even though the grid considered its path clear. Verified via a real Soldier1Data +
    // Soldier.prefab measurement: the bug inflated the world-space collider from 0.9x0.9 to
    // ~3.3x4.05 units and pathfinding clearance from 0 to 2 cells.
    [UnityTest]
    public IEnumerator Initialize_DoesNotResizeColliderFromSpriteBounds()
    {
        var gridGO = new GameObject("TestGridManager");
        gridGO.AddComponent<GridManager>();
        gridGO.AddComponent<GameManager>();

        var unitGO = new GameObject("Soldier", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(UnitMover), typeof(Soldier));
        var collider = unitGO.GetComponent<BoxCollider2D>();
        var authoredSize = new Vector2(0.06f, 0.06f);
        collider.size = authoredSize;

        var texture = new Texture2D(200, 200);
        var oversizedSprite = Sprite.Create(texture, new Rect(0, 0, 200, 200), new Vector2(0.5f, 0.5f), 100f);

        var data = ScriptableObject.CreateInstance<UnitData>();
        SetPrivateField(data, "icon", oversizedSprite);
        SetPrivateField(data, "maxHealth", 10);

        var soldier = unitGO.GetComponent<Soldier>();
        soldier.Initialize(data, Vector3.zero);

        yield return null;

        Assert.AreEqual(authoredSize, collider.size);

        Object.DestroyImmediate(unitGO);
        Object.DestroyImmediate(data);
        Object.DestroyImmediate(oversizedSprite);
        Object.DestroyImmediate(texture);
        Object.DestroyImmediate(gridGO);
    }
}
