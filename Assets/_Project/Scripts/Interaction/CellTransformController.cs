using UnityEngine;
using UnityEngine.EventSystems;

public class CellTransformController : MonoBehaviour
{
    [Header("Rotación")]
    [SerializeField] private float rotationSpeed = 0.15f;

    [Header("Escala")]
    [SerializeField] private float pinchSpeed = 0.003f;
    [SerializeField] private float minScale = 0.6f;
    [SerializeField] private float maxScale = 2.0f;

    private Vector3 initialScale;
    private float scaleMultiplier = 1f;

    private void Awake()
    {
        initialScale = transform.localScale;
    }

    private void Update()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (IsTouchOverUI(touch))
                return;

            if (touch.phase == TouchPhase.Moved)
            {
                float rotationAmount =
                    -touch.deltaPosition.x * rotationSpeed;

                transform.Rotate(
                    Vector3.up,
                    rotationAmount,
                    Space.World
                );
            }
        }
        else if (Input.touchCount == 2)
        {
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);

            if (IsTouchOverUI(touch1) ||
                IsTouchOverUI(touch2))
            {
                return;
            }

            Vector2 previous1 =
                touch1.position - touch1.deltaPosition;

            Vector2 previous2 =
                touch2.position - touch2.deltaPosition;

            float previousDistance =
                Vector2.Distance(previous1, previous2);

            float currentDistance =
                Vector2.Distance(
                    touch1.position,
                    touch2.position
                );

            float difference =
                currentDistance - previousDistance;

            scaleMultiplier +=
                difference * pinchSpeed;

            scaleMultiplier = Mathf.Clamp(
                scaleMultiplier,
                minScale,
                maxScale
            );

            transform.localScale =
                initialScale * scaleMultiplier;
        }
    }

    private bool IsTouchOverUI(Touch touch)
    {
        return EventSystem.current != null &&
               EventSystem.current.IsPointerOverGameObject(
                   touch.fingerId
               );
    }
}