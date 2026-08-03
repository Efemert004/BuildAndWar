using UnityEngine;

public class ExplosionManager : Singleton<ExplosionManager>
{
    private readonly EffectPooler<Explosion> pooler = new EffectPooler<Explosion>("Explosion");

    public void Spawn(Vector3 position, float diameter)
    {
        pooler.Spawn(position).Play(position, diameter);
    }
}
