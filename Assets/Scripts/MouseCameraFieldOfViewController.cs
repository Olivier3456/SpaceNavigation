using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseCameraFieldOfViewController : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private InputActionReference mouseScrollInputAction;
    [SerializeField] private bool orthographicCamera;

    [SerializeField, ShowIf("@!orthographicCamera")] private float fovChangeSpeed = 1f;
    [SerializeField, ShowIf("@!orthographicCamera")] private float minCameraFOV = 40f;
    [SerializeField, ShowIf("@!orthographicCamera")] private float maxCameraFOV = 80f;

    [SerializeField, ShowIf("@orthographicCamera")] private float sizeChangeSpeed = 1f;
    [SerializeField, ShowIf("@orthographicCamera")] private float minCameraSize = 1f;
    [SerializeField, ShowIf("@orthographicCamera")] private float maxCameraSize = 100f;


    void OnEnable()
    {
        mouseScrollInputAction.action.performed += OnMouseScrollActionPerformed;
        mouseScrollInputAction.action.Enable();
    }


    void OnDisable()
    {
        mouseScrollInputAction.action.performed -= OnMouseScrollActionPerformed;
        mouseScrollInputAction.action.Disable();
    }


    private void Start()
    {
        if (cam.orthographic != orthographicCamera)
        {
            cam.orthographic = orthographicCamera;
            
            if (cam.orthographic) Debug.LogWarning("Camera set to orthographic.");
            else Debug.LogWarning("Camera set to not orthographic.");
        }
    }

    private void OnMouseScrollActionPerformed(InputAction.CallbackContext context)
    {
        Vector2 scrollValue = context.ReadValue<Vector2>();
        // Debug.Log($"Scroll Value: {scrollValue}");
        SetCameraFOV(scrollValue);
        SetCameraOrthographicSize(scrollValue);
    }


    private void SetCameraFOV(Vector2 scrollValue)
    {
        if (orthographicCamera)
        {
            return;
        }

        float newFov = cam.fieldOfView - (scrollValue.y * fovChangeSpeed * cam.fieldOfView);
        float clampedNewFov = Mathf.Clamp(newFov, minCameraFOV, maxCameraFOV);
        cam.fieldOfView = clampedNewFov;
    }


    private void SetCameraOrthographicSize(Vector2 scrollValue)
    {
        if (!orthographicCamera)
        {
            return;
        }

        float newSize = cam.orthographicSize - (scrollValue.y * sizeChangeSpeed * cam.orthographicSize);
        float clampedNewSize = Mathf.Clamp(newSize, minCameraSize, maxCameraSize);
        cam.orthographicSize = clampedNewSize;
    }
}
