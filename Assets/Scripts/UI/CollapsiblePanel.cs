using UnityEngine;
using UnityEngine.UI;

public class CollapsiblePanel : MonoBehaviour
{
    [SerializeField] private GameObject[] content;
    [SerializeField] private Text toggleLabel;
    [SerializeField] private string expandedText = "<";
    [SerializeField] private string collapsedText = ">";

    private bool isExpanded = true;

    public bool IsExpanded => isExpanded;

    private void Start()
    {
        Apply();
    }

    public void Toggle()
    {
        isExpanded = !isExpanded;
        Apply();
    }

    private void Apply()
    {
        for (int i = 0; i < content.Length; i++)
        {
            content[i].SetActive(isExpanded);
        }

        if (toggleLabel != null)
        {
            toggleLabel.text = isExpanded ? expandedText : collapsedText;
        }
    }
}
