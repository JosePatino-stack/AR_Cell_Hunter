using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARSetupStatus : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private TMP_Text statusText;

    private int lastPlaneCount = -1;

    private void OnEnable()
    {
        ARSession.stateChanged += OnARStateChanged;
    }

    private void OnDisable()
    {
        ARSession.stateChanged -= OnARStateChanged;
    }

    private void Start()
    {
        UpdatePlaneStatus();
    }

    private void Update()
    {
        UpdatePlaneStatus();
    }

    private void UpdatePlaneStatus()
    {
        if (planeManager == null)
            return;

        int planeCount = planeManager.trackables.count;

        if (planeCount == lastPlaneCount)
            return;

        lastPlaneCount = planeCount;

        if (planeCount == 0)
        {
            SetStatus(
                "Mueve el teléfono para detectar una superficie"
            );
        }
        else
        {
            SetStatus(
                "Superficie detectada. Mueve el teléfono para explorar."
            );
        }

        Debug.Log(
            "[AR] Superficies detectadas: " + planeCount
        );
    }

    private void OnARStateChanged(
        ARSessionStateChangedEventArgs args)
    {
        Debug.Log(
            "[AR] Estado de la sesión: " + args.state
        );

        if (args.state == ARSessionState.Unsupported)
        {
            SetStatus(
                "Este dispositivo no es compatible con AR"
            );

            Debug.LogError(
                "[AR] Dispositivo no compatible con AR."
            );
        }
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}