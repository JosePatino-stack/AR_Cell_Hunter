using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectionController : MonoBehaviour
{
    [Header("Célula Animal")]
    [SerializeField] private TMP_Text animalStars;
    [SerializeField] private TMP_Text animalProgress;
    [SerializeField] private TMP_Text animalAscension;
    [SerializeField] private TMP_Text animalTotal;
    [SerializeField] private Button animalAscendButton;

    [Header("Célula Vegetal")]
    [SerializeField] private TMP_Text plantStars;
    [SerializeField] private TMP_Text plantProgress;
    [SerializeField] private TMP_Text plantAscension;
    [SerializeField] private TMP_Text plantTotal;
    [SerializeField] private Button plantAscendButton;

    private void Start()
    {
        Refresh();
    }

    private void Refresh()
    {
        RefreshAnimal();
        RefreshPlant();
    }

    private void RefreshAnimal()
    {
        CellType type = CellType.Animal;

        if (animalStars != null)
        {
            animalStars.text =
                CellProgress.GetStarsText(type);
        }

        if (animalProgress != null)
        {
            animalProgress.text =
                "Progreso: " +
                CellProgress.GetCycleCaptures(type) +
                " / " +
                CellProgress.GetTarget(type);
        }

        if (animalAscension != null)
        {
            animalAscension.text =
                "Ascensión: " +
                CellProgress.GetAscension(type);
        }

        if (animalTotal != null)
        {
            animalTotal.text =
                "Capturas históricas: " +
                CellProgress.GetTotalCaptures(type);
        }

        if (animalAscendButton != null)
        {
            animalAscendButton.interactable =
                CellProgress.CanAscend(type);
        }
    }

    private void RefreshPlant()
    {
        CellType type = CellType.Vegetal;

        if (plantStars != null)
        {
            plantStars.text =
                CellProgress.GetStarsText(type);
        }

        if (plantProgress != null)
        {
            plantProgress.text =
                "Progreso: " +
                CellProgress.GetCycleCaptures(type) +
                " / " +
                CellProgress.GetTarget(type);
        }

        if (plantAscension != null)
        {
            plantAscension.text =
                "Ascensión: " +
                CellProgress.GetAscension(type);
        }

        if (plantTotal != null)
        {
            plantTotal.text =
                "Capturas históricas: " +
                CellProgress.GetTotalCaptures(type);
        }

        if (plantAscendButton != null)
        {
            plantAscendButton.interactable =
                CellProgress.CanAscend(type);
        }
    }

    public void AscendAnimal()
    {
        if (CellProgress.Ascend(CellType.Animal))
        {
            Refresh();
        }
    }

    public void AscendPlant()
    {
        if (CellProgress.Ascend(CellType.Vegetal))
        {
            Refresh();
        }
    }
}