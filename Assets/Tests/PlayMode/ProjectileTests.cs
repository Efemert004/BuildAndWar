using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class ProjectileTests
{
    [UnityTest]
    public IEnumerator Spawn_TravelsFromOriginToTarget_ThenReturnsToPool()
    {
        var managerGO = new GameObject("ProjectileManager");
        var manager = managerGO.AddComponent<ProjectileManager>();

        yield return null;

        Vector3 from = Vector3.zero;
        Vector3 to = new Vector3(2f, 0f, 0f);

        manager.Spawn(from, to);

        yield return null;

        var projectile = Object.FindFirstObjectByType<Projectile>();
        Assert.IsNotNull(projectile);
        Assert.IsTrue(projectile.gameObject.activeSelf);

        yield return new WaitForSeconds(0.2f);

        Assert.IsFalse(projectile.gameObject.activeSelf);
        Assert.AreEqual(to, projectile.transform.position);

        Object.DestroyImmediate(projectile.gameObject);
        Object.DestroyImmediate(managerGO);
    }
}
