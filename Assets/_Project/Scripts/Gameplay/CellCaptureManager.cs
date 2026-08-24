using System.Collections;
using TMPro;
using UnityEngine;

public class CellCaptureManager : MonoBehaviour
{
    [Header("AR")]
    [SerializeField]
    private ARCellSpawner spawner;

    [Header("Interfaz")]
    [SerializeField]
    private TMP_Text cellNameText;

    [SerializeField]
    private TMP_Text starsText;

    [SerializeField]
    private TMP_Text resultText;

    [SerializeField]
    private GameObject captureButton;

    [SerializeField]
    private GameObject searchAgainButton;

    [Header("Panel informativo")]
    [SerializeField]
    private InfoPanelController infoPanel;

    [Header("Mensajes")]
    [SerializeField]
    private float hintDuration = 3f;

    private GameObject currentCell;
    private CellIdentity currentIdentity;

    private bool isCapturing;

    private Coroutine hintCoroutine;

    private void OnEnable()
    {
        if (spawner != null)
        {
            spawner.CellSpawned += OnCellSpawned;
        }
    }

    private void OnDisable()
    {
        if (spawner != null)
        {
            spawner.CellSpawned -= OnCellSpawned;
        }
    }

    private void Start()
    {
        if (captureButton != null)
            captureButton.SetActive(false);

        if (searchAgainButton != null)
            searchAgainButton.SetActive(false);

        if (resultText != null)
            resultText.text = "";
    }

    private void OnCellSpawned(
        GameObject cell,
        CellIdentity identity)
    {
        currentCell = cell;
        currentIdentity = identity;
        isCapturing = false;

        if (cellNameText != null)
        {
            cellNameText.text =
                identity.DisplayName;
        }

        if (starsText != null)
        {
            starsText.text =
                CellProgress.GetStarsText(
                    identity.Type
                );
        }

        ShowTemporaryHint(
            "Explora la célula antes de capturarla."
        );

        if (captureButton != null)
            captureButton.SetActive(true);

        if (searchAgainButton != null)
            searchAgainButton.SetActive(false);
    }

    public void CaptureCurrentCell()
    {
        if (isCapturing)
            return;

        if (currentCell == null ||
            currentIdentity == null)
        {
            Debug.LogWarning(
                "[Captura] No existe una célula activa."
            );

            return;
        }

        StartCoroutine(
            CaptureAnimation()
        );
    }

    private IEnumerator CaptureAnimation()
    {
        isCapturing = true;

        StopHint();

        if (infoPanel != null)
            infoPanel.Hide();

        if (captureButton != null)
            captureButton.SetActive(false);

        Transform target =
            currentCell.transform;

        Vector3 initialScale =
            target.localScale;

        Quaternion initialRotation =
            target.rotation;

        float elapsed = 0f;
        const float duration = 0.8f;

        while (elapsed < duration)
        {
            if (currentCell == null)
                yield break;

            elapsed += Time.deltaTime;

            float t =
                Mathf.Clamp01(
                    elapsed / duration
                );

            target.localScale =
                Vector3.Lerp(
                    initialScale,
                    Vector3.zero,
                    t
                );

            target.rotation =
                initialRotation *
                Quaternion.Euler(
                    0f,
                    360f * t,
                    0f
                );

            yield return null;
        }

        CellType type =
            currentIdentity.Type;

        string cellName =
            currentIdentity.DisplayName;

        int cycleCaptures =
            CellProgress.AddCapture(type);

        int targetCaptures =
            CellProgress.GetTarget(type);

        int ascension =
            CellProgress.GetAscension(type);

        string stars =
            CellProgress.GetStarsText(type);

        bool canAscend =
            CellProgress.CanAscend(type);

        Destroy(currentCell);

        currentCell = null;
        currentIdentity = null;

        if (cellNameText != null)
            cellNameText.text = "";

        if (starsText != null)
            starsText.text = stars;

        if (resultText != null)
        {
            resultText.text =
                "¡" +
                cellName +
                " capturada!\n" +
                stars +
                "\nProgreso: " +
                cycleCaptures +
                " / " +
                targetCaptures +
                "\nAscensión: " +
                ascension;

            if (canAscend)
            {
                resultText.text +=
                    "\n¡ASCENSIÓN DISPONIBLE!";
            }
        }

        if (searchAgainButton != null)
            searchAgainButton.SetActive(true);

        if (spawner != null)
            spawner.NotifyCellCaptured();

        Debug.Log(
            "[Captura] " +
            cellName +
            " | Progreso: " +
            cycleCaptures +
            "/" +
            targetCaptures +
            " | Ascensión: " +
            ascension +
            " | Estrellas: " +
            stars
        );

        isCapturing = false;
    }

    public void SearchAgain()
    {
        StopHint();

        if (searchAgainButton != null)
            searchAgainButton.SetActive(false);

        if (resultText != null)
            resultText.text = "";

        if (cellNameText != null)
            cellNameText.text = "";

        if (starsText != null)
            starsText.text = "☆☆☆☆☆";

        if (spawner != null)
            spawner.StartNewSearch();
    }

    private void ShowTemporaryHint(
        string message)
    {
        if (resultText == null)
            return;

        if (hintCoroutine != null)
            StopCoroutine(hintCoroutine);

        resultText.text = message;

        hintCoroutine =
            StartCoroutine(
                HideHintAfterDelay()
            );
    }

    private IEnumerator HideHintAfterDelay()
    {
        yield return new WaitForSeconds(
            hintDuration
        );

        if (resultText != null)
            resultText.text = "";

        hintCoroutine = null;
    }

    private void StopHint()
    {
        if (hintCoroutine != null)
        {
            StopCoroutine(hintCoroutine);
            hintCoroutine = null;
        }
    }
}