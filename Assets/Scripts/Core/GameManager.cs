using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private GridManager gridManager;

    public GridManager Grid => gridManager;

    protected override void Awake()
    {
        base.Awake();

        Application.targetFrameRate = 60;

        if (gridManager == null)
        {
            gridManager = GetComponent<GridManager>();
        }

        if (gridManager == null)
        {
            gridManager = FindFirstObjectByType<GridManager>();
        }

        // Forces creation now; nothing else touches this singleton before its own Update loop needs to run.
        _ = PlayerCommandController.Instance;
    }
}
