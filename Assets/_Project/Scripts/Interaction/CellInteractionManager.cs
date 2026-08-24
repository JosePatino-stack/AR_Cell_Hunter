using UnityEngine;
using UnityEngine.EventSystems;

public class CellInteractionManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Camera arCamera;
    [SerializeField] private LayerMask cellPartMask;
    [SerializeField] private InfoPanelController infoPanel;

    [Header("Configuración")]
    [SerializeField] private float maxTapMovement = 25f;

    private Vector2 touchStart;
    private int activeFinger = -1;
    private bool tapCandidate;

    private void Start()
    {
        if (arCamera == null)
            arCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.touchCount != 1)
        {
            tapCandidate = false;
            activeFinger = -1;
            return;
        }

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            if (IsOverUI(touch))
                return;

            activeFinger = touch.fingerId;
            touchStart = touch.position;
            tapCandidate = true;
        }

        if (touch.fingerId != activeFinger)
            return;

        if (touch.phase == TouchPhase.Moved)
        {
            float movement =
                Vector2.Distance(
                    touchStart,
                    touch.position
                );

            if (movement > maxTapMovement)
                tapCandidate = false;
        }

        if (touch.phase == TouchPhase.Ended)
        {
            if (tapCandidate && !IsOverUI(touch))
            {
                TrySelectPart(
                    touch.position
                );
            }

            tapCandidate = false;
            activeFinger = -1;
        }
    }

    private void TrySelectPart(Vector2 screenPosition)
    {
        if (arCamera == null)
            return;

        Ray ray =
            arCamera.ScreenPointToRay(
                screenPosition
            );

        if (Physics.Raycast(
                ray,
                out RaycastHit hit,
                10f,
                cellPartMask))
        {
            CellPartSelectable part =
                hit.collider.GetComponent<
                    CellPartSelectable
                >();

            if (part != null &&
                part.Data != null &&
                infoPanel != null)
            {
                infoPanel.Show(part.Data);
            }
        }
    }

    private bool IsOverUI(Touch touch)
    {
        return EventSystem.current != null &&
               EventSystem.current
                   .IsPointerOverGameObject(
                       touch.fingerId
                   );
    }
}