using UnityEngine;

public class EffectPooler<T> where T : Component
{
    private readonly string templateName;
    private GameObject template;

    public EffectPooler(string templateName)
    {
        this.templateName = templateName;
    }

    public T Spawn(Vector3 position)
    {
        if (template == null)
        {
            template = CreateTemplate();
        }

        GameObject instance = ObjectPoolManager.Instance.Get(template, position, Quaternion.identity);
        return instance.GetComponent<T>();
    }

    private GameObject CreateTemplate()
    {
        var obj = new GameObject(templateName, typeof(SpriteRenderer), typeof(T));
        obj.SetActive(false);

        return obj;
    }
}
