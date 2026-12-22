using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseCameraFieldOfViewController : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private InputActionReference mouseScrollInputAction;

    private float fovChangeIncrement = 2.5f;
    private float minCameraFOV = 40f; // Was 60 before, but the client wanted more zoom.
    private float maxCameraFOV = 80f;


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


    private void OnMouseScrollActionPerformed(InputAction.CallbackContext context)
    {
        Vector2 scrollValue = context.ReadValue<Vector2>();
        // Debug.Log($"Scroll Value: {scrollValue}");

        float newFov = cam.fieldOfView - (scrollValue.y * fovChangeIncrement);
        float clampedNewFov = Mathf.Clamp(newFov, minCameraFOV, maxCameraFOV);
        cam.fieldOfView = clampedNewFov;
    }
}
