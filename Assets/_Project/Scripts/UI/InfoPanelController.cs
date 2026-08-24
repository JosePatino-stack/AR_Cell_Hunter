using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InfoPanelController : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject panel;

    [Header("Contenido")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Image iconImage;

    private void Start()
    {
        Hide();
    }

    public void Show(CellPartData data)
    {
        if (data == null)
        {
            Debug.LogWarning(
                "[Interacción] El orgánulo no tiene datos asignados."
            );

            return;
        }

        if (panel != null)
            panel.SetActive(true);

        if (titleText != null)
            titleText.text = data.PartName;

        if (descriptionText != null)
            descriptionText.text = data.Description;

        if (iconImage != null)
        {
            if (data.Icon != null)
            {
                iconImage.sprite = data.Icon;
                iconImage.gameObject.SetActive(true);
            }
            else
            {
                iconImage.gameObject.SetActive(false);
            }
        }

        Debug.Log(
            "[Interacción] Orgánulo seleccionado: " +
            data.PartName
        );
    }

    public void Hide()
    {
        if (panel != null)
            panel.SetActive(false);
    }
}