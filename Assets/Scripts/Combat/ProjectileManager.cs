using UnityEngine;

public class ProjectileManager : Singleton<ProjectileManager>
{
    private readonly EffectPooler<Projectile> pooler = new EffectPooler<Projectile>("Projectile");

    public void Spawn(Vector3 from, Vector3 to)
    {
        pooler.Spawn(from).Fire(from, to);
    }
}
