using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseCameraFieldOfViewController : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private InputActionReference mouseScrollInputAction;

    [SerializeField] private float fovChangeSpeed = 1f;
    [SerializeField] private float minCameraFOV = 40f;
    [SerializeField] private float maxCameraFOV = 80f;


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

        float newFov = cam.fieldOfView - (scrollValue.y * fovChangeSpeed * cam.fieldOfView);
        float clampedNewFov = Mathf.Clamp(newFov, minCameraFOV, maxCameraFOV);
        cam.fieldOfView = clampedNewFov;
    }
}
