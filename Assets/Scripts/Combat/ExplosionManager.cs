using UnityEngine;

public class ExplosionManager : Singleton<ExplosionManager>
{
    private GameObject explosionTemplate;

    public void Spawn(Vector3 position, float diameter)
    {
        if (explosionTemplate == null)
        {
            explosionTemplate = CreateTemplate();
        }

        GameObject instance = ObjectPoolManager.Instance.Get(explosionTemplate, position, Quaternion.identity);
        Explosion explosion = instance.GetComponent<Explosion>();
        explosion.Play(position, diameter);
    }

    private GameObject CreateTemplate()
    {
        var template = new GameObject("Explosion", typeof(SpriteRenderer), typeof(Explosion));
        template.SetActive(false);

        return template;
    }
}
