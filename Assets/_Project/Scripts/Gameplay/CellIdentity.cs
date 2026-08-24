using UnityEngine;

public class CellIdentity : MonoBehaviour
{
    [Header("Identidad")]
    [SerializeField] private CellType cellType;
    [SerializeField] private string displayName;

    public CellType Type => cellType;

    public string DisplayName
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(displayName))
                return displayName;

            return cellType == CellType.Animal
                ? "Célula Animal"
                : "Célula Vegetal";
        }
    }
}