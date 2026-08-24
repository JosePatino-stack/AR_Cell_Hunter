using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARCellSpawner : MonoBehaviour
{
    [Header("AR")]
    [SerializeField]
    private ARRaycastManager raycastManager;

    [SerializeField]
    private ARPlaneManager planeManager;

    [SerializeField]
    private Camera arCamera;

    [Header("Prefabs")]
    [SerializeField]
    private GameObject animalCellPrefab;

    [SerializeField]
    private GameObject plantCellPrefab;

    [Header("Aparición")]
    [SerializeField]
    private float spawnHeight = 0.15f;

    [SerializeField]
    private float maxSpawnDistance = 1.5f;

    [SerializeField]
    private float preferredSpawnDistance = 1.0f;

    [Header("Interfaz")]
    [SerializeField]
    private TMP_Text statusText;

    private static readonly
        List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    private GameObject currentCell;

    private bool waitingForPlacement = true;

    public event
        Action<GameObject, CellIdentity>
        CellSpawned;

    public GameObject CurrentCell =>
        currentCell;

    private void Start()
    {
        SetStatus(
            "Mueve el teléfono para detectar una superficie"
        );
    }

    private void Update()
    {
        if (!waitingForPlacement ||
            currentCell != null)
        {
            return;
        }

        if (planeManager != null &&
            planeManager.trackables.count > 0)
        {
            SetStatus(
                "Toca una superficie para buscar una célula"
            );
        }

        if (Input.touchCount == 0)
            return;

        Touch touch =
            Input.GetTouch(0);

        if (touch.phase !=
            TouchPhase.Began)
        {
            return;
        }

        if (EventSystem.current != null &&
            EventSystem.current
                .IsPointerOverGameObject(
                    touch.fingerId
                ))
        {
            return;
        }

        if (!raycastManager.Raycast(
            touch.position,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            SetStatus(
                "No se detectó una superficie válida"
            );

            return;
        }

        SpawnRandomCell(
            hits[0].pose
        );
    }

    private void SpawnRandomCell(
        Pose pose)
    {
        GameObject prefab =
            UnityEngine.Random.Range(
                0,
                2
            ) == 0
                ? animalCellPrefab
                : plantCellPrefab;

        if (prefab == null)
        {
            Debug.LogError(
                "[AR] Falta asignar un prefab de célula."
            );

            return;
        }

        Vector3 basePosition =
            pose.position;

        if (arCamera != null)
        {
            Vector3 cameraPosition =
                arCamera.transform.position;

            Vector3 direction =
                basePosition -
                cameraPosition;

            direction.y = 0f;

            float distance =
                direction.magnitude;

            if (distance >
                maxSpawnDistance)
            {
                if (direction.sqrMagnitude >
                    0.001f)
                {
                    direction.Normalize();

                    basePosition =
                        cameraPosition +
                        direction *
                        preferredSpawnDistance;

                    basePosition.y =
                        pose.position.y;
                }
            }
        }

        Vector3 position =
            basePosition +
            Vector3.up *
            spawnHeight;

        Quaternion rotation =
            Quaternion.identity;

        if (arCamera != null)
        {
            Vector3 lookDirection =
                arCamera.transform.position -
                position;

            lookDirection.y = 0f;

            if (lookDirection.sqrMagnitude >
                0.001f)
            {
                rotation =
                    Quaternion.LookRotation(
                        lookDirection.normalized,
                        Vector3.up
                    );
            }
        }

        currentCell =
            Instantiate(
                prefab,
                position,
                rotation
            );

        CellIdentity identity =
            currentCell.GetComponent<
                CellIdentity
            >();

        if (identity == null)
        {
            Debug.LogError(
                "[AR] El prefab no posee CellIdentity."
            );

            Destroy(currentCell);

            currentCell = null;

            return;
        }

        waitingForPlacement = false;

        SetPlaneTracking(false);

        SetStatus(
            "¡" +
            identity.DisplayName +
            " encontrada!"
        );

        Debug.Log(
            "[AR] Encuentro generado: " +
            identity.DisplayName
        );

        CellSpawned?.Invoke(
            currentCell,
            identity
        );
    }

    public void NotifyCellCaptured()
    {
        currentCell = null;

        waitingForPlacement = false;

        SetStatus(
            "Captura completada"
        );
    }

    public void StartNewSearch()
    {
        if (currentCell != null)
        {
            Destroy(currentCell);

            currentCell = null;
        }

        SetPlaneTracking(true);

        waitingForPlacement = true;

        SetStatus(
            "Mueve el teléfono para buscar otra célula"
        );

        Debug.Log(
            "[AR] Nueva búsqueda iniciada."
        );
    }

    private void SetPlaneTracking(
        bool enabled)
    {
        if (planeManager == null)
            return;

        if (enabled)
        {
            planeManager.enabled = true;
        }

        foreach (
            ARPlane plane
            in planeManager.trackables)
        {
            plane.gameObject.SetActive(
                enabled
            );
        }

        if (!enabled)
        {
            planeManager.enabled = false;
        }
    }

    private void SetStatus(
        string message)
    {
        if (statusText != null)
        {
            statusText.text =
                message;
        }
    }
}