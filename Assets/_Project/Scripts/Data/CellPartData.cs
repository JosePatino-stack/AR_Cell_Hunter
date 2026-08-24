using UnityEngine;

[CreateAssetMenu(
    fileName = "CellPartData",
    menuName = "AR Cell Hunter/Cell Part Data"
)]
public class CellPartData : ScriptableObject
{
    [Header("Información")]
    [SerializeField] private string partName;

    [TextArea(3, 6)]
    [SerializeField] private string description;

    [Header("Imagen")]
    [SerializeField] private Sprite icon;

    public string PartName => partName;
    public string Description => description;
    public Sprite Icon => icon;
}