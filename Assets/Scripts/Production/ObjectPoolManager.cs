using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager : Singleton<ObjectPoolManager>
{
    private readonly Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();
    private readonly Dictionary<GameObject, GameObject> instanceToPrefab = new Dictionary<GameObject, GameObject>();

    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
    {
        Queue<GameObject> queue = GetOrCreateQueue(prefab);

        GameObject instance;

        if (queue.Count > 0)
        {
            instance = queue.Dequeue();
            instance.transform.SetParent(parent, worldPositionStays: true);
            instance.transform.SetPositionAndRotation(position, rotation);
            instance.SetActive(true);
        }
        else
        {
            instance = Instantiate(prefab, position, rotation, parent);
            instanceToPrefab[instance] = prefab;
            instance.SetActive(true);
        }

        return instance;
    }

    public void Release(GameObject instance)
    {
        if (instance == null)
        {
            return;
        }

        instance.SetActive(false);

        if (instanceToPrefab.TryGetValue(instance, out GameObject prefab))
        {
            GetOrCreateQueue(prefab).Enqueue(instance);
        }
    }

    private Queue<GameObject> GetOrCreateQueue(GameObject prefab)
    {
        if (!pools.TryGetValue(prefab, out Queue<GameObject> queue))
        {
            queue = new Queue<GameObject>();
            pools[prefab] = queue;
        }

        return queue;
    }
}
