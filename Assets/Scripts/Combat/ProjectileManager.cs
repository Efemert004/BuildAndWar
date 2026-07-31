using UnityEngine;

public class ProjectileManager : Singleton<ProjectileManager>
{
    private GameObject projectileTemplate;

    public void Spawn(Vector3 from, Vector3 to)
    {
        if (projectileTemplate == null)
        {
            projectileTemplate = CreateTemplate();
        }

        GameObject instance = ObjectPoolManager.Instance.Get(projectileTemplate, from, Quaternion.identity);
        Projectile projectile = instance.GetComponent<Projectile>();
        projectile.Fire(from, to);
    }

    private GameObject CreateTemplate()
    {
        var template = new GameObject("Projectile", typeof(SpriteRenderer), typeof(Projectile));
        template.SetActive(false);

        return template;
    }
}
