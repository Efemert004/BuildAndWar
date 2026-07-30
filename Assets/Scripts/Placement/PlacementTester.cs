using UnityEngine;

// Geçici test scripti: Faz 3'te gerçek üretim menüsü UI'ı geldiğinde silinecek.
public class PlacementTester : MonoBehaviour
{
    [SerializeField] private BuildingData[] testBuildings;

    private void Update()
    {
        for (int i = 0; i < testBuildings.Length && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                BuildingPlacementController.Instance.BeginPlacement(testBuildings[i]);
            }
        }
    }
}
